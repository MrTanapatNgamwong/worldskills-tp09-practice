import pandas as pd
import numpy as np
from sklearn.cluster import KMeans
from itertools import combinations
from collections import Counter

customers_df = pd.read_csv('customers.csv')
sales_df = pd.read_csv('sales_transactions_cleaned.csv')

total_purchase = sales_df.groupby('customer_id')['transaction_id'].nunique().reset_index()
avg_purchase_value = sales_df.groupby('customer_id')['price'].mean().reset_index()

total_purchase.columns = ['customer_id' , 'total_purchase']
avg_purchase_value.columns = ['customer_id' , 'avg_purchase_value']

customers_df = customers_df.merge(total_purchase , on='customer_id' , how='left')
customers_df = customers_df.merge(avg_purchase_value , on='customer_id' , how='left')
customers_df.fillna(0 , inplace=True)

X = customers_df[['total_purchase' , 'avg_purchase_value']]
kmeans = KMeans(n_clusters = 3 , random_state = 42 , n_init = 10)
customers_df['cluster_label'] = kmeans.fit_predict(X) + 1

transaction_product = sales_df.groupby('transaction_id')['product_id'].apply(list)
pair_count = Counter()

for product in transaction_product:
    for pair in combinations(sorted(product) , 2):
        pair_count[pair] += 1

product_affinity = {}
for (p1 , p2) , count in pair_count.items():
    if p1 not in product_affinity:
        product_affinity[p1] = []
    if p2 not in product_affinity:
        product_affinity[p2] = []
    product_affinity[p2] = ((p1 , count))
    product_affinity[p1] = ((p2 , count))

for products , related_product in product_affinity.items():
    product_affinity[products] = [p for p , _ in sorted(related_product , key= lambda x : [1] , reverse=True)[:3]]

recommendation = []

for _ , row in customers_df.iterrows():
    customer_id = row['customer_id']
    cluster = row['cluster_label']
    purchase_product = set(sales_df[sales_df['customer_id'] == customer_id]['product_id'])

    cluster_customers = customers_df[customers_df['cluster_label'] == cluster]['customer_id']
    cluster_products = sales_df[sales_df['customer_id'].isin(cluster_customers)]['product_id']

    common = Counter(cluster_products)
    sorted_product = [p for p , _ in common.most_common() if p not in purchase_product]
    recommended = sorted_product[:3]

    if len(recommendation) < 3:
        additional_product = []
        for p in purchase_product:
            additional_product = product_affinity.get(p , [])
    additional_product = [p for p , _ in additional_product if p not in purchase_product and p not in recommended]
    recommended.extend(additional_product[:(3 - len(recommended))])

    recommendation.append([customer_id , cluster] + recommended[:3])

recommendation_df = pd.DataFrame(recommendation , columns=["customer_id" , "cluster_label" , "recommended_product_1" , "recommended_product_2" , "recommended_product_3"])
recommendation_df.to_csv('Session5_Segmentation_and_Recommendations.csv' , index=False)