import pandas as pd
from pymongo import MongoClient
import os

MONGO_CONNECTION_STRING = "mongodb+srv://mtesla_db_user:7PTtlLhiaIVThE3v@cluster0.bo7bro1.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0"
MONGO_DB = "pppk"
MONGO_COLLECTION = "data"

mongo_client = MongoClient(MONGO_CONNECTION_STRING)
mongo_db = mongo_client[MONGO_DB]
mongo_collection = mongo_db[MONGO_COLLECTION]

CLINICAL_DATA_FILE = r"C:\Users\marko\Desktop\TCGA_clinical_survival_data.tsv"
clinical_data_df = pd.read_csv(CLINICAL_DATA_FILE, sep="\t", index_col="bcr_patient_barcode")

updated_count = 0
not_found_count = 0

for document in mongo_collection.find():
    patient_id = document["patient_id"]
    base_patient_id = patient_id[:12]
    if base_patient_id in clinical_data_df.index:
        clinical_row = clinical_data_df.loc[base_patient_id]
        fields_to_update = {
            "DSS": int(clinical_row["DSS"]) if not pd.isna(clinical_row["DSS"]) else None,
            "OS": int(clinical_row["OS"]) if not pd.isna(clinical_row["OS"]) else None,
            "clinical_stage": clinical_row["clinical_stage"] if pd.notna(clinical_row["clinical_stage"]) else None
        }
        mongo_collection.update_one({"_id": document["_id"]}, {"$set": fields_to_update})
        updated_count += 1
    else:
        not_found_count += 1

print(f"Clinical data merged. Updated: {updated_count}, Not found: {not_found_count}")
