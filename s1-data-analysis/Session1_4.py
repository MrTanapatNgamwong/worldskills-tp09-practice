import pandas as pd
import matplotlib.pyplot as plt
from matplotlib.backends.backend_pdf import PdfPages

products_df = pd.read_csv('products.csv')
sales_df = pd.read_csv('sales_transactions.csv')

products_df['price'] = products_df['price'].replace(r'[\$,]' , '' , regex=True).astype(float)
products_df['cost'] = products_df['cost'].replace(r'[\$,]' , '' , regex=True).astype(float)
sales_df['price'] = pd.to_numeric(sales_df['price'] , errors='coerce')

merged_df = sales_df.merge(products_df , on='product_id' , how='left' , suffixes=("_trans" , "_prod"))

merged_df['total_revenue'] = (merged_df['quantity'] * merged_df['price_trans']) - merged_df['discount_amount']

product_summary = merged_df.groupby(['category' , 'product_name'] , as_index=False).agg(
    total_quantity_sold = ('quantity' , 'sum'),
    total_revenue = ('total_revenue' , 'sum')
)

product_summary['profit_margin'] = products_df['price'] - products_df['cost']

top_sell = product_summary.sort_values(by='total_quantity_sold' , ascending=False).head(3)

category_revenue = product_summary[product_summary['category'].isin(["Pastry" , "Bread" , "Tarte"])].groupby('category')['total_revenue'].sum()

with PdfPages('Session1_ProductPerformance.pdf')as pdf:
    plt.figure(figsize=(10,6))
    category_revenue.plot(kind='bar' , color = ['red' , 'blue' , 'green'])
    plt.title('Total revenue by product category')
    plt.xlabel('Category')
    plt.ylabel('Total revenue')
    plt.xticks(rotation=0)
    plt.tight_layout()
    pdf.savefig()
    plt.close()

    fig , ax = plt.subplots(figsize=(10,6))
    ax.axis('tight')
    ax.axis('off')
    plt.title('Top 3 best-selling products')
    table_data = [['Product name' , 'Total quantity sold' , 'Total revenue']] + top_sell[['product_name' , 'total_quantity_sold' , 'total_revenue']].values.tolist()
    table = ax.table(cellText=table_data , colLabels=None , cellLoc='center' , loc='center')
    table.auto_set_font_size(False)
    table.set_fontsize(10)
    plt.tight_layout()
    pdf.savefig()
    plt.close()

