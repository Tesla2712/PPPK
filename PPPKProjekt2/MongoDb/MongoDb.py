import os
import io
import pandas as pd
from pymongo import MongoClient
from minio import Minio

MINIO_URL = "regoch.net:9000"
MINIO_USER = "minioAdmin"
MINIO_PASSWORD = "supersecretpassword"
MINIO_BUCKET = "tesla-pppk"

MONGO_URL = "mongodb+srv://mtesla_db_user:7PTtlLhiaIVThE3v@cluster0.bo7bro1.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0"
MONGO_DB_NAME = "pppk"
MONGO_COLLECTION_NAME = "data"

TARGET_GENES = [
    "C6orf150", "CCL5", "CXCL10", "TMEM173", "CXCL9", "CXCL11",
    "NFKB1", "IKBKE", "IRF3", "TREX1", "ATM", "IL6", "IL8"
]

minio_client = Minio(
    MINIO_URL,
    access_key=MINIO_USER,
    secret_key=MINIO_PASSWORD,
    secure=False
)

mongo_client = MongoClient(MONGO_URL)
database = mongo_client[MONGO_DB_NAME]
collection = database[MONGO_COLLECTION_NAME]

inserted_count = 0
skipped_count = 0

objects_list = minio_client.list_objects(MINIO_BUCKET)

for obj in objects_list:
    if not obj.object_name.endswith("PANCAN"):
        continue
    cohort_name = obj.object_name.replace(".tsv", "")
    print(f"Processing {obj.object_name} (cohort: {cohort_name})")
    try:
        response = minio_client.get_object(MINIO_BUCKET, obj.object_name)
        content_bytes = io.BytesIO(response.read())
        df = pd.read_csv(content_bytes, sep="\t", index_col=0)
        df = df.transpose()

        genes_found = list(set(TARGET_GENES) & set(df.columns))
        if not genes_found:
            print(f"No target genes in {cohort_name}, skipping.")
            skipped_count += 1
            continue

        for patient_id, row in df.iterrows():
            document = {
                "patient_id": patient_id,
                "cancer_cohort": cohort_name,
                "genes": {gene: row[gene] for gene in genes_found if pd.notna(row[gene])}
            }
            collection.insert_one(document)
            inserted_count += 1

        print(f"Inserted {len(df)} patients from {cohort_name}")

    except Exception as e:
        print(f"Failed to process {obj.object_name}: {e}")
        skipped_count += 1

print(f"Done. Inserted: {inserted_count} patients. Skipped: {skipped_count} cohorts.")
