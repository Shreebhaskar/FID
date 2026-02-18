
CREATE OR ALTER   PROC [dbo].[APP_SP_REPORT_GetTransactionAmountBasedonProviderTypeAndDate]
@START_DATE datetime,
@END_DATE datetime
as 
begin

select 
cast(TRANSACTION_INITIATION_TIME as date) as TRANSACTION_DATE,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as Mpaisa,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Mpaisa_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Mpaisa_Total,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as Master,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Master_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Master_Total,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as Visa,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Visa_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Visa_Total,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as BSPDebitCard,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as BSPDebitCard_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as BSPDebitCard_Total,
ROUND(isnull(sum(isnull(TRANSACTION_AMOUNT,0)) + sum(isnull(TRANSACTION_FEES,0)),0),2) as Total_with_charges
from APP_IMMIGRATION_PAYMENT_TRANSACTION with(nolock)
where PAYMENT_RESPONSE_CODE_VALUE = 'SUCSS'and SOURCE_PRIMARY_KEY in (select PERMIT_APPLICATION_ID from APP_PERMIT_APPLICATION with(nolock))
and (@START_DATE is null OR cast(TRANSACTION_INITIATION_TIME as date) >= cast(@START_DATE as date))
and (@END_DATE is null OR cast(TRANSACTION_INITIATION_TIME as date) <= cast(@END_DATE as date))
GROUP BY cast(TRANSACTION_INITIATION_TIME as date)
order by cast(TRANSACTION_INITIATION_TIME as date)

select 
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as Mpaisa,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Mpaisa_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'MPISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Mpaisa_Total,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as Master,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Master_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'MASTR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Master_Total,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as Visa,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Visa_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'VISA' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as Visa_Total,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_AMOUNT,0) else 0 end),0),2) as BSPDebitCard,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as BSPDebitCard_Charges,
ROUND(isnull(sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_AMOUNT,0) else 0 end) + sum(case when PROVIDER_TYPE_VALUE = 'BSPCR' then isnull(TRANSACTION_FEES,0) else 0 end),0),2) as BSPDebitCard_Total,
ROUND(isnull(sum(isnull(TRANSACTION_AMOUNT,0)) + sum(isnull(TRANSACTION_FEES,0)),0),2) as Total_with_charges
from APP_IMMIGRATION_PAYMENT_TRANSACTION with(nolock)
where PAYMENT_RESPONSE_CODE_VALUE = 'SUCSS'and SOURCE_PRIMARY_KEY in (select PERMIT_APPLICATION_ID from APP_PERMIT_APPLICATION with(nolock))
and (@START_DATE is null OR cast(TRANSACTION_INITIATION_TIME as date) >= cast(@START_DATE as date))
and (@END_DATE is null OR cast(TRANSACTION_INITIATION_TIME as date) <= cast(@END_DATE as date))


end



