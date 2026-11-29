import pandas as pd
import numpy as np
import re 
from dateutil import parser

customers_df = pd.read_csv('customers.csv')
sales_df = pd.read_csv('sales_transactions.csv')

customers_df['age'] = customers_df['age'].fillna(customers_df['age'].median())
customers_df['phone_number'] = customers_df['phone_number'].fillna('0')
sales_df['promotion_id'] = sales_df['promotion_id'].fillna('0')

def fix_date_format(date_str):
    try:
        parsered_date = parser.parse(date_str , dayfirst = False)
        return parsered_date
    except :
        try:
            parsered_date = parser.parse(date_str , dayfirst = True)
            return parsered_date
        except :
            return pd.to_datetime(np.random.choice(pd.date_range("2021/01/01" , "2024/12/31")))

def add_random_time(date_col):
    random_hour = np.random.randint(9,16)
    random_minute = np.random.randint(0,59)
    return date_col + pd.to_timedelta(random_hour , unit='h') + pd.to_timedelta(random_minute , unit='m')

customers_df['join_date'] = customers_df['join_date'].astype(str).apply(fix_date_format)
customers_df['last_purchase_date'] = customers_df['last_purchase_date'].astype(str).apply(fix_date_format)
sales_df['date'] = sales_df['date'].astype(str).apply(fix_date_format)

customers_df['join_date'] = customers_df['join_date'].apply(add_random_time)
customers_df['last_purchase_date'] = customers_df['last_purchase_date'].apply(add_random_time)
sales_df['date'] = sales_df['date'].apply(add_random_time)

customers_df['phone_number'] = customers_df['phone_number'].apply(lambda x: re.sub(r'[^\d+]' , '0' , x))

customers_df.to_csv('customers_cleaned.csv' , index=False)
sales_df.to_csv('sales_transactions_cleaned.csv' , index=False)
