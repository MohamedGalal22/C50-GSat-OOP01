namespace OOPSession01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //  Struct is a value type, so when a DeliveryAddress variable is copied into another variable,
            //    a new copy of the data is created.
            //  Modifying the copy does not affect the original variable.

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //  Class is a Reference Type. When it is copied, both variables reference the same object in memory.
            //  Therefore, modifying the object through one variable affects the other variable. 
            #endregion
        }
    }
}
