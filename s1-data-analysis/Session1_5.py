import pandas as pd
import numpy as np
import matplotlib.pyplot as plt
from matplotlib.backends.backend_pdf import PdfPages

customers_df = pd.read_csv('customers.csv')

age_bin = [18 , 24 , 34 , 44 , np.inf]
age_label = ["18-24" , "25-34" , "35-44" , "45+"]
customers_df['age_group'] = pd.cut(customers_df['age'] , bins=age_bin , labels=age_label , right=True)

age_distribution = customers_df['age_group'].value_counts().sort_index()

customers_df = customers_df[customers_df['gender'].isin(['M' , 'F'])]
gender_distribution = customers_df['gender'].value_counts(normalize=True) * 100
gender_data = gender_distribution.round(2).reset_index()

customers_df['membership_status'] = customers_df['membership_status'].str.capitalize()
avg_spending = customers_df.groupby('membership_status')['total_spending'].mean().round(2).reset_index()

with PdfPages('Session1_CustomerAnalysis.pdf')as pdf:
    plt.figure(figsize=(10,6))
    age_distribution.plot(kind='bar' , color=['red' , 'blue' , 'green' , 'yellow'])
    plt.title('Distribution of customer age groups')
    plt.xlabel('Age groups')
    plt.ylabel('Distribution')
    plt.xticks(rotation=0)
    plt.tight_layout()
    pdf.savefig()
    plt.close()

    fig , ax = plt.subplots(figsize=(10,6))
    ax.axis('tight')
    ax.axis('off')
    plt.title('Percentage distribution of customer gender')
    table_data = [["Gender" , "Distribution (%)"]] + gender_data.values.tolist()
    table = ax.table(cellText=table_data , colLabels=None , cellLoc='center' , loc='center')
    table.auto_set_font_size(False)
    table.set_fontsize(10)
    plt.tight_layout()
    pdf.savefig()
    plt.close()
    
    fig , ax = plt.subplots(figsize=(10,6))
    ax.axis('tight')
    ax.axis('off')
    plt.title('Average spending per loyalty tier')
    table_data = [["Loyal tier" , "Average spending ($)"]] + avg_spending.values.tolist()
    table = ax.table(cellText=table_data , colLabels=None , cellLoc='center' , loc='center')
    table.auto_set_font_size(False)
    table.set_fontsize(10)
    plt.tight_layout()
    pdf.savefig()
    plt.close()