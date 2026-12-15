using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return;

            string[] tokens = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Stack<double> stack = new Stack<double>();

            bool isValid = true;

            foreach (string token in tokens)
            {

                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else if (token == "+" || token == "-" || token == "*" || token == "/" || token == "^")
                {
                    if (stack.Count < 2)
                    {
                        isValid = false;
                        break;
                    }

                    double right = stack.Pop();
                    double left = stack.Pop();
                    double result = 0;

                    switch (token)
                    {
                        case "+": result = left + right; break;
                        case "-": result = left - right; break;
                        case "*": result = left * right; break;
                        case "/":
                            if (right == 0) { isValid = false; }
                            else { result = left / right; }
                            break;
                        case "^": result = Math.Pow(left, right); break;
                    }

                    if (!isValid) break;
                    stack.Push(result);
                }
                else
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid && stack.Count == 1)
            {
                Console.WriteLine(stack.Pop());
            }
            else
            {
                Console.WriteLine("NULL");
            }
        }
    }
 }

