public class Enum
{
    public enum durum : Enum, IComparable, IConvertible, ISpanFormattable, IFormattable  
   {  
       beklemede = 1,  
       altyaziBeklemede = 2,  
       onayli = 3  
   }
public enum yetki : Enum, IComparable, IConvertible, ISpanFormattable, IFormattable  
   {  
       admin = 1,
    yazar = 2,
    kullanici = 3
   }  
}
