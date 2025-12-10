List < int > numbers= [];
bool exit = true;
while (exit)
{
    Console.WriteLine("===================================================\n" +
        "P - Print numbers\n" +
        "A - Add a number\n" +
        "M - Display mean of the numbers\n" +
        "AA - Add multiple numbers \n" +
        "S - Display the smallest number\n" +
        "L - Display the largest number\n" +
        "F - Find a number\n" +
        "C - Clear the whole list\n" +
        "ST - Sort the list (ASC - DESC)\n" +
        "Q - Quit\n" +
        "===================================================");
    Console.Write("==> ");
    string choice = Console.ReadLine().ToUpper();
    switch (choice)
    {
        case "P":
            if (numbers.Count == 0)
                Console.WriteLine($"[] - the list is empty");
            else
            {
                Console.Write("[");
                for (int i = 0; i < numbers.Count; i++)
                {
                    Console.Write($"{numbers[i]} ");
                }
                Console.WriteLine("]");
            }
            break;
            case "A":
            Console.Write("Enter number to add : ");
            int numToAdd = Convert.ToInt32(Console.ReadLine());
            numbers.Add(numToAdd);
            Console.WriteLine($"{numToAdd} added");
            break;
            case "M":
            if (numbers.Count == 0) {
                Console.WriteLine($"Can't get mean [] - the list is empty ");
            } else {
                int sum = 0;
                for (int i = 0; i < numbers.Count; i++)
                {
                    sum += numbers[i];
                }
                Console.WriteLine($"Mean : {sum / numbers.Count}");
            }
                
            break;
        case"AA":
                Console.Write("Enter numbers separated by spaces : ");
                string[] input = Console.ReadLine().Split(' ');
                for(int i =0;i<input.Length;i++)
                {
                    numbers.Add(Convert.ToInt32(input[i]));
                }
                Console.WriteLine($"Numbers added successfully");
            break;
        case "S":
            if (numbers.Count == 0)
            {
                Console.WriteLine($"Can't get Smallest number [] - the list is empty ");
            }
            else { 
            int min = int.MaxValue;
            for(int i =0;i<numbers.Count; i++)
            {
                if(min> numbers[i])
                {
                    min=numbers[i];
                }
                
            }
                Console.WriteLine($"The smallest number : {min}");
            }
            break;
        case "L":
            if (numbers.Count == 0)
            {
                Console.WriteLine($"Can't get Largest number [] - the list is empty ");
            }
            else
            {
                int max = int.MinValue;
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (max < numbers[i])
                    {
                        max = numbers[i];
                    }

                }
                Console.WriteLine($"The largest number : {max}");

            }
            break;
            case "F":
            if (numbers.Count == 0)
            {
                Console.WriteLine($"Can't apply search [] - the list is empty ");
            }
            else
            {
                Console.Write("Enter the number to search : ");
                int search = Convert.ToInt32(Console.ReadLine());
                int found = -1;
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (search == numbers[i])
                    {
                        found = i;
                        break;
                    }
                    
                }
                if(found != -1)
                {
                    
                    Console.WriteLine($"Needed number ({search}) in index : {found} ");
                }
                else
                {
                    Console.WriteLine($"Needed number ({search}) not in the list ");

                }
            }
            break;
            case "C":
                numbers.Clear();
            Console.WriteLine("List cleared successfully");
            break;
            case "ST":
            
            if (numbers.Count == 0)
            {
                Console.WriteLine($"Can't sort [] - the list is empty ");
            }
            else
            {
                Console.Write("Choose sorting order (1 - ASC / 2 - DESC): ");
                int order = Convert.ToInt32(Console.ReadLine());
                if (order == 1) {
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        for (int j = i + 1; j < numbers.Count; j++)
                        {
                            if (numbers[j] < numbers[i])
                            {
                                int temp = numbers[i];
                                numbers[i] = numbers[j];
                                numbers[j] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List Sorted ASC successfully");
                }
                else if (order == 2) {
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        for (int j = i + 1; j < numbers.Count; j++)
                        {
                            if (numbers[j] > numbers[i])
                            {
                                int temp = numbers[i];
                                numbers[i] = numbers[j];
                                numbers[j] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List Sorted DESC successfully");
                }
                else
                {
                    Console.WriteLine("Invalid sorting order choice");
                    
                }

                
            }
            break;
        case "Q":
            exit = false;
            break;
                



        default:
            Console.WriteLine("Invalid input please try again");
            break;
    }

}
