using System.Reflection;

namespace Calculator
{

	using System;
    using static System.Net.Mime.MediaTypeNames;

	public class CalcEngine
	{
		//
		// Operation Constants.
		//
		public enum Operator : int
		{
			eUnknown = 0,
			eAdd = 1,
			eSubtract = 2,
			eMultiply = 3,
			eDivide = 4,
			ePower = 5, //Добавил операцию возведения в степень
			eSquare = 6 //Добавил два квадрата
		}

		//
		// Module-Level Constants
		//

		private static double negativeConverter = -1;
		// TODO: Upgrade the version number to 3.0.1.1
		private static string versionInfo = "Calculator v2.0.1.1";

		//
		// Module-level Variables.
		//

		private static double numericAnswer;
		private static string stringAnswer;
		private static Operator calcOperation;
		private static double firstNumber;
		private static double secondNumber;
		private static bool secondNumberAdded;
		private static bool decimalAdded;

		//
		// Class Constructor.
		//

		public CalcEngine()
		{
			decimalAdded = false;
			secondNumberAdded = false;
		}

		//
		// Returns the custom version string to the caller.
		//

		public static string GetVersion()
		{
			return (versionInfo);
		}
		//
		// Called when the Date key is pressed.
		//

		public static string GetDate()
		{
			DateTime curDate = new DateTime();
			curDate = DateTime.Now;

			stringAnswer = String.Concat(curDate.ToShortDateString(), " ", curDate.ToLongTimeString());

			return (stringAnswer);
		}

		//
		// Called when a number key is pressed on the keypad.
		//

		public static string CalcNumber(string KeyNumber)
		{
			stringAnswer = stringAnswer + KeyNumber;
			return (stringAnswer);
		}

		//
		// Called when an operator is selected (+, -, *, /)
		//

		public static void CalcOperation(Operator calcOper)
		{
			if (stringAnswer != "" && !secondNumberAdded)
			{
				firstNumber = System.Convert.ToDouble(stringAnswer);
				calcOperation = calcOper;
				stringAnswer = "";
				decimalAdded = false;
			}
		}

		//
		// Called when the +/- key is pressed.
		//

		public static string CalcSign()
		{
			double numHold;

			if (stringAnswer != "")
			{
				numHold = System.Convert.ToDouble(stringAnswer);
				stringAnswer = System.Convert.ToString(numHold * negativeConverter);
			}

			return (stringAnswer);
		}

		//
		// Called when the . key is pressed.
		//

		public static string CalcDecimal()
		{
			if (!decimalAdded && !secondNumberAdded)
			{
				if (stringAnswer != "")
					stringAnswer = stringAnswer + ".";
				else
					stringAnswer = "0.";

				decimalAdded = true;
			}

			return (stringAnswer);
		}

		//
		// Called when = is pressed.
		//

		public static string CalcEqual()
		{
			bool validEquation = false;

			if (stringAnswer != "")
			{
				secondNumber = System.Convert.ToDouble(stringAnswer);
				secondNumberAdded = true;

				switch (calcOperation)
				{
					case Operator.eUnknown:
						validEquation = false;
						break;

					case Operator.eAdd:
						numericAnswer = firstNumber + secondNumber;
						validEquation = true;
						break;

					case Operator.eSubtract:
						numericAnswer = firstNumber - secondNumber;
						validEquation = true;
						break;

					case Operator.eMultiply:
						numericAnswer = firstNumber * secondNumber;
						validEquation = true;
						break;

					case Operator.eDivide:
						numericAnswer = firstNumber / secondNumber;
						validEquation = true;
						break;

					case Operator.ePower: //
						numericAnswer = Math.Pow(firstNumber, secondNumber);
						validEquation = true;
						break;

					default:
						validEquation = false;
						break;
				}

				if (validEquation)
					stringAnswer = System.Convert.ToString(numericAnswer);
			}

			return (stringAnswer);
		}

		//
		// Resets the various module-level variables for the next calculation.
		//

		public static void CalcReset()
		{
			numericAnswer = 0;
			firstNumber = 0;
			secondNumber = 0;
			stringAnswer = "";
			calcOperation = Operator.eUnknown;
			decimalAdded = false;
			secondNumberAdded = false;
		}
		//Добавляю новые методы для инженерного калькулятора 
		//возведение в степень 
		public static string CalcPower()
		{
			if (stringAnswer != "" && !secondNumberAdded)
			{
				firstNumber = System.Convert.ToDouble(stringAnswer);
				calcOperation = Operator.ePower;
				stringAnswer = "";
				decimalAdded = false;
			}
			return stringAnswer;
		}
		public static string CalcSquareRoot() //Квадратный корень
		{
			if (stringAnswer != "")
			{
				double number = System.Convert.ToDouble(stringAnswer);
				if (number >= 0)
				{
					double result = Math.Sqrt(number);
					stringAnswer = result.ToString();
				}
				else
				{
					stringAnswer = "Ошибка";
				}
			}
			return stringAnswer;
		}
		public static string CalcReciprocal() //Обратное значение
		{
			if (stringAnswer != "")
			{
				double number = System.Convert.ToDouble(stringAnswer);
				if (number != 0)
				{
					double result = 1.0 / number;
					stringAnswer = result.ToString();
				}
				else
				{
					stringAnswer = "Ошибка";
				}
			}
			return stringAnswer;
		}
		public static string CalcSquare() //Квадрат числа
		{
			if (stringAnswer != "")
			{
				double number = System.Convert.ToDouble(stringAnswer);
				double result = number * number;
				stringAnswer = result.ToString();
			}
			return stringAnswer;
		}
		public static string CalcFactorial()  //факториал числа
		{
			if (stringAnswer != "")
			{
				double number = System.Convert.ToDouble(stringAnswer);
				if (number >= 0 && Math.Floor(number) == number)
				{
					int n = (int)number;
					long result = 1;
					for (int i = 2; i <= n; i++) // Вычисляем факториал
					{
						result *= i;
					}
					stringAnswer = result.ToString();
				}
				else
				{
					stringAnswer = "Ошибка";
				}
			}
			return stringAnswer;
		}
		public static string CalcCubeRoot()  //Кубический корень
		{
			if (stringAnswer != "")
			{
				double number = System.Convert.ToDouble(stringAnswer);
				double result = Math.Pow(number, 1.0 / 3.0);
				result = Math.Round(result, 10);
				stringAnswer = result.ToString();
			}
			return stringAnswer;
		}

		public static string SolutionQuagratic(double a, double b, double c)
		{
			if (a == 0) return "Ошибка: а = 0";
			double d = b * b - 4 * a * c;
			if (d < 0)
			{
				double real = -b / (2 * a);
				double imag = Math.Sqrt(-d) / (2 * a);
				string x1, x2;

				if (imag == 1)
				{
					x1 = $"{real: F2}";
					x2 = $"{real: F2}";
				}
				else
				if (imag == -1)
				{
					x1 = $"{real: F2}";
					x2 = $"{real: F2}";
				}
				else
				{
					x1 = $"{real:F2} + {imag:F2}";
					x2 = $"{real:F2} - {imag:F2}";
				}
				return $"x1 = {x1}, x2 = {x2}";
			}
			else
				if (Math.Abs(d) < 1e-10)
			{
				double x = -b / (2 * a);
				return $"x1 = {x:F2}, x2 = {x:F2}";
			}
			else 
			{
				double x1=(-b + Math.Sqrt(d)) / (2 * a);
                double x2 = (-b - Math.Sqrt(d)) / (2 * a);
				return $"x1={x1:F2}, x2={x2:F2}";
            }
		}
	}
}