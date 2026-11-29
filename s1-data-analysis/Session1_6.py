import pandas as pd
from statsmodels.tsa.arima.model import ARIMA
from sklearn.metrics import mean_absolute_error

sales_df = pd.read_csv('sales_transactions_cleaned.csv')

sales_df['date'] = pd.to_datetime(sales_df['date'])
sales_df['total_revenue'] = (sales_df['quantity'] * sales_df['price']) - sales_df['discount_amount']
daily_sales = sales_df.groupby('date')['total_revenue'].sum().reset_index()

daily_sales.set_index('date' , inplace=True)

# Arima 
model = ARIMA(daily_sales['total_revenue'] , order=(5,1,0))
fitted_model = model.fit()

future_forcast = fitted_model.forecast(steps = 30)

mae = mean_absolute_error(daily_sales['total_revenue'][-30:] , future_forcast[:30]);
print(f'Mean Absolute Error (MAE) : {mae:.2f}')

future_date = pd.date_range(daily_sales.index[-1] + pd.Timedelta(days=1) , periods=30 , freq='D')
future_df = pd.DataFrame({'Date' : future_date , 'Predicted_Sales' : future_forcast})

future_df['Date'] = future_df['Date'].dt.date


# Result Date format = MM/dd/yyyy
future_df.to_csv('Session1_SalesForecast.csv' , index=False)
