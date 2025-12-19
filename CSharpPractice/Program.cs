

//int MultiplyOfMaxAndMinNumbers(int[] arr, int[] nums)
//{
//    int max = arr[0];
//    int min = nums[0];
//    int result = 1;

//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i] > max)
//            max = arr[i];
//    }
//    for (int i = 0; i < nums.Length; i++)
//    {
//        if (nums[i] < min)
//            min = nums[i];
//    }
//    result = max * min;
//    return result;
//}

//int[] arr = [3, 5, 9, 12];
//int[] nums = [5, 8, 1, 4];

//Console.WriteLine(MultiplyOfMaxAndMinNumbers(arr,nums));


//string CheckArrayElement(string[] arr)
//{
//    string a = "Salam";
//    string result = "";
//    foreach (var item in arr)
//    {
//        if (item == a)
//        {
//            result = "Icindedir";
//        }
//        else
//            result = "Icinde deyil";

//    }
//    return result;
//}

//string[] arr = ["Sagol", "Millet", "Pa101", "Salam"];

//Console.WriteLine(CheckArrayElement(arr));



//int SumOfAverageOfArraysElements(int[] arr, int[] nums)
//{
//    int sum1 = 0;
//    int sum2 = 0;
//    int average1 = 1;
//    int average2 = 1;
//    int result = 0;

//    for (int i = 0; i < arr.Length; i++)
//    {
//        sum1 += arr[i];
//        average1 = sum1 / arr.Length;
//    }
//    for (int i = 0; i < nums.Length; i++)
//    {
//        sum2 += nums[i];
//        average2 = sum2 / nums.Length;
//    }
//    result = average1 + average2;
//    return result;
//}

//int[] arr = [3, 5, 0, 8];
//int[] nums = [10, 8, 6, 12];

//Console.WriteLine(SumOfAverageOfArraysElements(arr,nums));


//int FindEvenNumbers(int[] arr)
//{
//    int count = 0;
//    int[] result = Array.FindAll(arr , n => n % 2 < 1);

//    foreach (var n in result)
//    {
//        count++;
//    }
//    return count;
//}

//int[] arr = [3, 5, 8, 9, 6];

//Console.WriteLine(FindEvenNumbers(arr));

//int FindArrayElements(int[] arr)
//{
//    int multiply = 1;
//    int[] result = Array.FindAll(arr, n => n > 1 && n < 20);
//    foreach (var n in result)
//    {
//        multiply *= n;
//    }
//    return multiply;
//}

//int[] arr = [-1, 25, 10, 3, 4];
//Console.WriteLine(FindArrayElements(arr));



//string[] names = ["Icardi", "Osimhen", "Sane", "Sara"];

//string[] UpperAllWords(string[] names)
//{
//    for (int i = 0; i < names.Length; i++)
//    {
//        names[i] = names[i].ToUpper();
//    }
//    return names;
//}

//void ShowAllWords(string[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        Console.WriteLine(arr[i]);
//    }
//}

//ShowAllWords(UpperAllWords(names));


//string[] names = ["Ismayil", "Aytac", "Zamin", "Fatih", "Flora"];

//void FindNamesStartsWithF(string[] names, string a)
//{
//    string[] result = Array.FindAll(names, name => name.Trim().StartsWith(a));
//    foreach (var name in result)
//    {
//        Console.WriteLine(name);
//    }
//}

//string a = "F";
//FindNamesStartsWithF(names, a);


//string[] names = ["Azerbaycan", "Aytac", "Zamin", "Ismayil", "Fatih", "Flora"];

//string FindLongestElement(string[] names)
//{
//    string max = names[0];
//    int result = names[0].Length;
//    for (int i = 0; i < names.Length; i++)
//    {
//        if (names[i].Length > result)
//        {
//            max = names[i];
//        }
//    }
//    return max;
//}

//Console.WriteLine(FindLongestElement(names));


//string[] arr = ["hello", "goodbye", "error", "fail"];
//void ReplaceItem(string[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i]=="error")
//        {
//            arr[i]=arr[i].Replace("error", "success");
//            Console.WriteLine(arr[i]);
//        }
//    }
//    foreach (var item in arr)
//    {
//        Console.WriteLine(item);
//    }
//}
//ReplaceItem(arr);

//string[] cars = ["Opel", "BMW", "Mercedes", "Toyota"];

//int FindCountOfItems(string[] arr, char a)
//{
//    int count = 0;
//    foreach (var item in arr)
//    {
//        bool check = item.Contains(a);
//        if (check)
//        {
//            count++;
//        }
//    }
//    return count;
//}

//Console.WriteLine(FindCountOfItems(cars, 'e'));

//string[] names = ["Elcin", "Ismayil", "Ugur", "Eli", "Fatih"];

//void FindElements(string[] names)
//{
//    int count = 0;
//    string [] result = Array.FindAll(names, name => name.Length > 5);
//    foreach (var item in result)
//    {
//        Console.WriteLine(item);
//    }
//}

//FindElements(names);

//string[] names = ["sane", "osimhen", "icardi", "muslera"];

//void UpperFirstElements(string arr)
//{
//    foreach (var item in arr)
//    {
        
//    }
//}








