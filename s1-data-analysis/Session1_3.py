import pandas as pd
import matplotlib.pyplot as plt
from matplotlib.backends.backend_pdf import PdfPages

sales_df = pd.read_csv('sales_transactions.csv')

sales_df['date'] = pd.to_datetime(sales_df['date'])
sales_df['month'] = sales_df['date'].dt.to_period('M')
sales_df['total_sales_revenue'] = (sales_df['quantity'] * sales_df['price']) - sales_df['discount_amount']

montry_sales = sales_df.groupby(sales_df['month']).agg(
    total_sales_revenue = ('total_sales_revenue' , 'sum'),
    transaction_count = ('transaction_id' , 'count')
).reset_index()

montry_sales['average_order_value'] = montry_sales['total_sales_revenue'] / montry_sales['transaction_count']

top_month = montry_sales.nlargest(3 , 'total_sales_revenue')

with PdfPages('Session1_SalesTrends.pdf')as pdf:
    plt.figure(figsize=(10,6))
    plt.plot(montry_sales['month'].dt.to_timestamp() , montry_sales['total_sales_revenue'] , marker = 'o' , color = 'red')
    plt.title('Total sales revenue per month')
    plt.xlabel('Month')
    plt.ylabel('Total sales revenue')
    plt.xticks(rotation=45)
    plt.tight_layout()
    pdf.savefig()
    plt.close()
    
    plt.figure(figsize=(10,6))
    plt.plot(montry_sales['month'].dt.to_timestamp() , montry_sales['transaction_count'] , marker = 'o' , color = 'blue')
    plt.title('Number of transactions per month')
    plt.xlabel('Month')
    plt.ylabel('Number of transactions')
    plt.xticks(rotation=45)
    plt.tight_layout()
    pdf.savefig()
    plt.close()
    
    plt.figure(figsize=(10,6))
    plt.plot(montry_sales['month'].dt.to_timestamp() , montry_sales['average_order_value'] , marker = 'o' , color = 'green')
    plt.title('Average order value per month')
    plt.xlabel('Month')
    plt.ylabel('Average order value')
    plt.xticks(rotation=45)
    plt.tight_layout()
    pdf.savefig()
    plt.close()

    fig , ax = plt.subplots(figsize=(10,6))
    ax.axis('tight')
    ax.axis('off')
    plt.title('Top 3 months by sales revenue')
    table_data = [['Month' , 'Total sales revenue']] + top_month[['month' , 'total_sales_revenue']].values.tolist()
    table = ax.table(cellText=table_data , colLabels=None , cellLoc='center' , loc='center')
    table.auto_set_font_size(False)
    table.set_fontsize(10)
    plt.tight_layout()
    pdf.savefig()
    plt.close()



