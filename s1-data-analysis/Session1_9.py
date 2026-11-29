import pandas as pd

sales_df = pd.read_csv('sales_transactions_cleaned.csv')

sales_df['date'] = pd.to_datetime(sales_df['date'])
sales_df['month'] = sales_df['date'].dt.to_period('M')

sales_df['total_revenue'] = (sales_df['quantity'] * sales_df['price']) - sales_df['discount_amount']

total_revenue = sales_df.groupby('customer_id')['total_revenue'].sum()
total_transaction = sales_df.groupby('customer_id')['transaction_id'].count()
total_month  = sales_df.groupby('customer_id')['month'].nunique()

average_purchase_value = total_revenue / total_transaction
purchase_frequency = total_transaction / total_month

cltv = average_purchase_value * purchase_frequency * 36

cltv_df = cltv.reset_index()
cltv_df.columns = [['customer_id' , 'cltv']]
cltv_df['cltv'] = cltv_df['cltv'].round(2)
cltv_df.to_csv('Session1_CLTV.csv' , index=False)