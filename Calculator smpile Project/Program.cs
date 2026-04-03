using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
/* This simple Project in My Way 
 * and in this aother class i creat this simple project with  my teacher Mohammeda-Abu Hadhood way
 */
class clsCalculator
{
    private float _LastNumber = 0;
    private float _Result = 0;
    private string _LastOpertion = "Clear";
    private bool _IsZero(float Number)
    {
        return (Number <= 0);
    }

    public void Add(float Number)
    {
        _LastNumber = Number;
        _LastOpertion = "Adding";
        _Result += Number;

    }
    public void Subtract(float Number)
    {
        _LastNumber = Number;
        _LastOpertion = "Subtract";
        _Result -= Number;
    }


    public void Maltipluy(float Number)
    {
        _LastNumber = Number;
        _LastOpertion = "Maltipluy";
        _Result *= Number;
    }

    public bool Dived(float Number)
    {
        bool Success = true;
        if (_IsZero(Number))
        {
            _LastNumber = Number;
            _LastOpertion = "Dviding";
            _Result /= 1;
             Success = false;
        }

        else
        {
            _LastNumber = Number;
            _LastOpertion = "Dviding";
            _Result/= Number ;
             Success = true;
        }
        return Success;
        
    }
    public void Clear()
    {
        _Result = 0;
        _LastOpertion = "Clear";
        _LastNumber = 0;
    }
    public float GetFinalResult()
    {
        return  _Result ;
    }

    public void PrintResult()
    {
        Console.WriteLine("{0} {1} : {2}" ,_LastOpertion , _LastNumber, _Result);
    }



}

class MyclsCalculator
{
    private double _Z = 0;
    public void Add(double Number )
    {
        _Z += Number;
    }
   
    
    public void PrintResult()
    {
        Console.WriteLine(_Z);
    }
    private bool _IsEmpty()
    {
        return( _Z == 0 ) ? true : false;
    }
    public void Clear()
    {
        if ( _IsEmpty())
        {
            return;
        }

        else
        {
            _Z = 0 ;
        }

    }
    public double Maltiply( double Number )
    {
        return _Z*= Number;
    }


    public double Substrut(double Number)
    {
        return _Z -= Number;
    }


    public double Divide(double Number)
    {


        return (Number == 0) ? throw new DivideByZeroException("You Can't Divid This Number On Zero") : (_Z /= Number);
    }


}

class Program
{
    static void Main()
    {

        clsCalculator c = new clsCalculator();
        c.Add(10);
        c.PrintResult();

        c.Add(100);
        c.PrintResult();

        c.Subtract(10);
        c.PrintResult();

        c.Subtract(50);
        c.PrintResult();


        c.Dived(0);
        c.PrintResult();

        c.Dived(2);
        c.PrintResult();

        c.Maltipluy(10);
        c.PrintResult();

        c.Maltipluy(5);
        c.PrintResult();

        Console.WriteLine(c.GetFinalResult());
        c.Clear();
        c.PrintResult();






    }
}
      



 