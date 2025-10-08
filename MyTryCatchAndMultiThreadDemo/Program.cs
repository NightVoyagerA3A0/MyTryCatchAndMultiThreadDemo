// See https://aka.ms/new-console-template for more information

using System.Reflection.Metadata.Ecma335;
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
            public float OnInvoke(List<float> args, MathFunctions thisFunction)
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
                float first = args[0];
                //return 2*first - (float)args.Sum();
                return first - (float)args.Skip(1).Sum();
            }

            public float DivisionLogic(List<float> args)
            {
                try
                {
                    if (args == null || args.Count < 2)
                    {
                        Console.WriteLine($"[Warning]Invalid args: Null list");
                        throw new ArgumentException("Invalid args: Null or too few elements.");
                        //return 0f;
                    }


                    if (args.Skip(1).Any(v => v == 0))
                    {
                        Console.WriteLine($"[Warning]Invalid args: divisor equals 0.");
                        throw new DivideByZeroException("Invalid args: divisor equals 0.");
                        //return 0f;
                    }

                    if (args[0] == 0)
                    {
                        return 0f;
                    }

                    float first = args[0];

                    for (int i = 1; i < args.Count; i++)
                    {
                        first /= args[i];
                    }

                    return first;
                }

                catch
                {

                }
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