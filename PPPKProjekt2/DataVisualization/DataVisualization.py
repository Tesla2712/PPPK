from pymongo import MongoClient
import matplotlib.pyplot as plt
import os

MONGO_URL = "mongodb+srv://mtesla_db_user:7PTtlLhiaIVThE3v@cluster0.bo7bro1.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0"
MONGO_DB_NAME = "pppk"
MONGO_COLLECTION_NAME = "data"

mongo_client = MongoClient(MONGO_URL)
mongo_db = mongo_client[MONGO_DB_NAME]
mongo_collection = mongo_db[MONGO_COLLECTION_NAME]

def visualize_gene_expression(patient_id):
    patient_data = mongo_collection.find_one({"patient_id": patient_id})
    if not patient_data:
        print(f"Patient {patient_id} not found.")
        print("Available sample IDs:")
        for doc in mongo_collection.find().limit(110000):
            print("-", doc["patient_id"])
        return

    genes_data = patient_data["genes"]

    plt.figure(figsize=(10, 5))
    plt.bar(genes_data.keys(), genes_data.values(), color="#2ca02c")
    plt.xticks(rotation=45)
    plt.title(f"Gene Expression for {patient_id}")
    plt.xlabel("Genes")
    plt.ylabel("Expression Level")
    plt.tight_layout()
    plt.show()

if __name__ == "__main__":
    input_patient_id = input("Please enter the patient ID: ").strip()
    visualize_gene_expression(input_patient_id)
