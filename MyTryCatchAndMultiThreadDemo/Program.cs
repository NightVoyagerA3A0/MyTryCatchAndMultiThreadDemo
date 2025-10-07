// See https://aka.ms/new-console-template for more information

using System.Security.Cryptography.X509Certificates;

namespace AscensionPath
{
    public enum MathFunctions
    {
        add,
        minus,
        time,
        division,
    }
    public delegate float MathEventHandle(List<float> args);
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");
        }
    
   


        public class MathEvents
        {



        }

        public class MathConsole
        {
            public static event MathEventHandle? MathAddEvent;
            public static event MathEventHandle? MathMinusEvent;
            public static event MathEventHandle? MathTimeEvent;
            public static event MathEventHandle? MathDivisionEvent;
            //配合歪门邪道使用
            //public Dictionary<MathFunctions,MathEventHandle> funclist = new Dictionary<MathFunctions,MathEventHandle>
            //{
            //    {MathFunctions.add,MathAddEvent},
            //    {MathFunctions.minus ,MathMinusEvent},
           //     {MathFunctions.time ,MathTimeEvent},
           //     {MathFunctions.division ,MathDivisionEvent},
           // };
 

            //public List<Array> funcList = new List<Array>();
            
            
            public MathConsole()
            {
                MathAddEvent += AddLogic;
                MathMinusEvent += MinusLogic;
                MathTimeEvent += DivisionLogic;
                MathDivisionEvent += DivisionLogic;

            }
            public float OnInvoke(List<float> args , MathFunctions thisFunction)
            {
                float result = 0;
                switch (thisFunction)
                {
                    case MathFunctions.add:
                        ;
                        return MathAddEvent?.Invoke(args) ?? 0f;
                    case MathFunctions.minus:
                        
                        return MathMinusEvent?.Invoke(args) ?? 0f;
                    case MathFunctions.time:
                        MathTimeEvent?.Invoke(args);
                        return MathTimeEvent?.Invoke(args) ?? 0f;
                    case MathFunctions.division:

                        return MathDivisionEvent?.Invoke(args) ?? 0f;
                    default:
                        return result;
                            
                }
            }

            public float AddLogic(List<float> args)
            {
                return (float)args.Sum();
            }

            public float MinusLogic(List<float> args)
            {
                float arg0 = args[0];
                return 2*arg0 - (float)args.Sum();
            }

            public float DivisionLogic(List<float> args)
            {
                if(args.Any( v => v == 0))
                {
                    return 0f;
                }
                //float arg0 = args[0];
                //return 2 * arg0 - (float)args.Sum();

                //?连除还真不好搞，连乘同理，那先不搞了,两个都定义到DivisionLogic上。
                return 0f;
            }

            //歪门邪道其之一
            // public float OnInvokelinq(List<float> args, MathFunctions inputFunction)
            // {
            //     float result = 0;
            //     var thisFunction = funclist.First(d => d.Value == inputFunction).Key;
            //      thisFunction.Invoke(args);
            //      return result;
            //  }
            public void Run()
            {

            }
        }
     }

}