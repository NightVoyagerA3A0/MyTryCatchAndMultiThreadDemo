// See https://aka.ms/new-console-template for more information

using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;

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
            MathConsole console = new MathConsole();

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
                Random rng = new Random();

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
                        //MathTimeEvent?.Invoke(args);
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
                        Console.WriteLine($"[Warning][MathLogic.cs]");
                        throw new ArgumentException("Invalid args: Null or too few elements.");
                        //return 0f;
                    }


                    if (args.Skip(1).Any(v => v == 0))
                    {
                        Console.WriteLine($"[Warning][MathLogic.cs]");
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

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return float.NaN;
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
                bool thisExitYesNO = false;
                List<float> thisList = new List<float>([1, 2, 3, 4, 5]);
                List<float> errorList = new List<float>([1, 2, 0, 4, 5]);
                List<float> errorNullList =  null;
                List<float> errorLackArgList = new List<float>([1]);
                List<List<float>> argsList = new List<List<float>>();
                argsList.Add(thisList);
                argsList.Add(errorList);
                argsList.Add(errorNullList);
                argsList.Add(errorLackArgList);
                while (!thisExitYesNO)
                {
                    Console.WriteLine("测试开始！已经定义了一个数组！只能输入代码得到结果:");
                    string name = Console.ReadLine();
                    if (MathFunctions.TryParse(name, out MathFunctions thisfunc)) {

                        for(int i = 0; i < argsList.Count; i++)
                        {
                            var onDisplay = OnInvoke(argsList[i], thisfunc);
                            Console.WriteLine($"数组{i}的运算结果是:{onDisplay.ToString() ?? "NaN"}");

                            
                        }
                        
                    }
                    else if(name == "exit" || name == "x")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"不正确的运算符：{name}");
                    }
                }

            }
        }
    }

}