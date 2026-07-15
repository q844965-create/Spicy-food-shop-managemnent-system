using System;

namespace nawab_sweets.Model_classes
{
    internal class Expenses
    {
        public int ExpenseId { get; set; }
        public decimal ExpenseAmount { get; set; }
        public string ExpenseCategory { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string ExpenseDescription { get; set; }
        public Expenses() {}

        public Expenses(int expenseId, decimal expenseAmount, string expenseCategory, DateTime expenseDate, string expenseDescription)
        {
            ExpenseId = expenseId;
            ExpenseAmount = expenseAmount;
            ExpenseCategory = expenseCategory;
            ExpenseDate = expenseDate;
            ExpenseDescription = expenseDescription;
        }
    }
}