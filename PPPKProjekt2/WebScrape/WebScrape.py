from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.chrome.service import Service
from webdriver_manager.chrome import ChromeDriverManager
from bs4 import BeautifulSoup
import urllib
import time 
from time import sleep
import os
import gzip
import shutil

download_path = r'C:\Users\marko\Desktop\Scrape data'
prefs = {'download.default_directory' : download_path}
option = webdriver.ChromeOptions()
option.add_experimental_option('detach', True)
option.add_experimental_option('prefs', prefs)

url = 'https://xenabrowser.net/datapages/?host=https%3A%2F%2Ftcga.xenahubs.net&removeHub=https%3A%2F%2Fpancanatlas.xenahubs.net'
service = Service(ChromeDriverManager().install())
driver = webdriver.Chrome(service=service, options=option)
driver.get(url)
time.sleep(2)

allElements = driver.find_elements(By.TAG_NAME, 'a')
elements = []
for e in allElements:
    if ('TCGA' in e.text):
        elements.append(e)     
elements.pop(0)
counter = 0
for ex in range(38):
    elements[0].click()
    time.sleep(2)
    downloadElements = driver.find_elements(By.TAG_NAME, 'a')
    for ele in downloadElements:
        try:
            if (ele.text == 'IlluminaHiSeq pancan normalized'):
                ele.click()
                time.sleep(2)
                link = driver.find_elements(By.TAG_NAME, 'a')
                for l in link:
                    if ('.gz' in l.text):
                        l.click()
                        time.sleep(10)       
                    
                driver.back()
                time.sleep(2)
                break
        except:
            print("Error!")
    driver.back()
    time.sleep(2)
    elements.clear()
    allElements.clear()
    allElements = driver.find_elements(By.TAG_NAME, 'a')
    for e in allElements:
        if ('TCGA' in e.text):
            elements.append(e)
    elements.pop(0)
    for y in range(counter + 1):
        elements.pop(0)
    counter = counter + 1
driver.close()

location = download_path
def extract(dir):
    ext = '.gz'
    os.chdir(dir)
    for item in os.listdir(dir):
        if item.endswith(ext):
            name = os.path.abspath(item)
            file_name = (os.path.basename(name)).rsplit('.', 1)[0]
            with gzip.open(name, "rb") as f_in, open(file_name, "wb") as f_out:
                shutil.copyfileobj(f_in, f_out)
            os.remove(name)

extract(location)
