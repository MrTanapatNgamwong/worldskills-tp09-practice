import pandas as pd 
import numpy as np

products_df = pd.read_csv('products.csv')
sales_df = pd.read_csv('sales_transactions_cleaned.csv')

products_df = products_df.dropna(subset=["product_id" , "price" , "cost"])
products_df['price'] = products_df['price'].replace(r'[\$,]' , '' , regex=True).astype(float)
products_df['cost'] = products_df['cost'].replace(r'[\$,]' , '' , regex=True).astype(float)
sales_df['total_revenue'] = (sales_df['quantity'] * sales_df['price']) - sales_df['discount_amount']

product_sales = sales_df.groupby('product_id').agg(
    total_quantity_sold = ('quantity' , 'sum'),
    total_revenue = ('total_revenue' , 'sum')
).reset_index()

product_sales = product_sales.merge(products_df[['cost' , 'product_id']] , on='product_id' , how='left')
product_sales['total_cost'] = product_sales['total_quantity_sold'] * product_sales['cost']
product_sales['profit_margin'] = (product_sales['total_revenue'] - product_sales['total_cost']) / product_sales['total_revenue']
product_sales = product_sales[['product_id' , 'total_quantity_sold' , 'total_revenue' , 'profit_margin']]

product_sales.to_csv('Session5_Product_Performance.csv' , index=False)

sales_df['date'] = pd.to_datetime(sales_df['date'])
sales_df['month'] = sales_df['date'].dt.to_period('M')

montry_sales = sales_df.groupby(['month' , 'product_id']).agg(
    total_quantity = ('quantity' , 'sum'),
    avg_price = ('price' , 'mean')
).reset_index()

montry_sales['quantity_change'] = montry_sales.groupby('product_id')['total_quantity'].pct_change()
montry_sales['price_change'] = montry_sales.groupby('product_id')['avg_price'].pct_change()
montry_sales = montry_sales.dropna()

montry_sales['price_elasticity_of_demand'] = montry_sales['quantity_change'] / montry_sales['price_change']
PED_Value = montry_sales.groupby('product_id')['price_elasticity_of_demand'].mean().reset_index()

PED_Value = PED_Value.merge(product_sales[['product_id' , 'profit_margin']] , on='product_id' , how='left')

PED_Value['suggested_price_change'] = np.where(PED_Value['price_elasticity_of_demand'] > 1 , -5 , np.where(PED_Value['price_elasticity_of_demand'] < 0.5 , 5 , 0))

PED_Value = PED_Value[['product_id' , 'price_elasticity_of_demand' , 'suggested_price_change']]
PED_Value.to_csv('Session5_Price_Analysis.csv' , index=False)