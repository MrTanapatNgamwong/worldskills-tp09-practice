import pandas as pd

customers_df = pd.read_csv('customers_cleaned.csv')
cltv_df = pd.read_csv('Session1_CLTV.csv')

merged_df = customers_df.merge(cltv_df , on='customer_id' , how='inner')

merged_df['churned'] = merged_df['churned'].astype(str).str.lower() == "true"

total_customer = len(merged_df)
churned_customer = merged_df['churned'].sum()
churned_rate = (churned_customer / total_customer) * 100

avg_cltv_churned = merged_df.loc[merged_df['churned'] == True , 'cltv'].mean()
avg_cltv_active = merged_df.loc[merged_df['churned'] == False , 'cltv'].mean()

churn_analysis = pd.DataFrame({"churned_rate" : [round(churned_rate , 2)],
                               "avg_cltv_churned" : [round(avg_cltv_churned , 2)],
                               "avg_cltv_active" : [round(avg_cltv_active , 2)]})

churn_analysis.to_csv('Session1_Churn_Analysis.csv' , index=False)

