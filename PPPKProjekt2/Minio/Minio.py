from minio import Minio
import os

LOCAL_SCRAPED_DIR = r"C:\Users\marko\Desktop\Scrape data"

MINIO_SERVER = "regoch.net:9000"
MINIO_USER = "minioAdmin"
MINIO_PASSWORD = "supersecretpassword"
MINIO_BUCKET = "tesla-pppk"

minio_client = Minio(
    MINIO_SERVER,
    access_key=MINIO_USER,
    secret_key=MINIO_PASSWORD,
    secure=False
)

bucket_exists = minio_client.bucket_exists(MINIO_BUCKET)
if not bucket_exists:
    minio_client.make_bucket(MINIO_BUCKET)
    print(f"Bucket {MINIO_BUCKET} created.")
else:
    print(f"Bucket {MINIO_BUCKET} already exists.")

for local_file in os.listdir(LOCAL_SCRAPED_DIR):
    if local_file.endswith("PANCAN"):
        local_file_path = os.path.join(LOCAL_SCRAPED_DIR, local_file)
        minio_object_name = local_file  
        try:
            minio_client.fput_object(MINIO_BUCKET, minio_object_name, local_file_path)
            print(f"Uploaded: {local_file} to MinIO bucket: {MINIO_BUCKET}/{minio_object_name}")
        except Exception as e:
            print(f"Error uploading {local_file}: {e}")

print("All data has been successfully uploaded.")
