import pandas as pd

sales_df = pd.read_csv('sales_transactions.csv')
products_df = pd.read_csv('products.csv')
customers_df = pd.read_csv('customers.csv')

def report_data(df:pd.DataFrame , filename):
    Rows = df.head()
    Types = df.dtypes
    Value = df.isnull()

    report = f'Filename : {filename} \n\n'
    report += 'First 5 Rows : \n\n'
    report += str(Rows) + '\n\n'
    report += 'Types : \n\n'
    report += str(Types) + '\n\n'
    report += 'Missing Value : \n\n'
    report += str(Value) + '\n\n'

    return report

sales_report = report_data(sales_df , 'sales_transactions.csv')
products_report = report_data(products_df , 'products.csv')
customers_report = report_data(customers_df , 'customers.csv')

all_report = sales_report + '\n' + products_report + '\n' + customers_report

with open('Session1_DataExploration.txt' , 'w' , encoding='UTF-8')as f:
    f.write(all_report)