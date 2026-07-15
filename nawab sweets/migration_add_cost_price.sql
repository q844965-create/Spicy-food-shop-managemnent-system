-- Run this against your nawab_sweets database
-- Part 1: Add ProductCostPrice column to Products table

ALTER TABLE Products 
ADD COLUMN ProductCostPrice DECIMAL(10,2) NOT NULL DEFAULT 0 
AFTER ProductPrice;
