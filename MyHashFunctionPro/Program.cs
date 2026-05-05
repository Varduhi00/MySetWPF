// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;

Console.WriteLine("Hello, World!");
 string input=string.Empty;
{
    Console.Write("> ");
    input=Console.ReadLine();
    Console.WriteLine($"Folding: {FoldingHash(input)}");
}

static int FoldingHash(string input)
{
    int hashValue = 0;
    int startIndex = 0;
    int currentFourBytes;

do
{
    currentFourBytes=GetNextBytes(startIndex, input);
    unchecked
    {
        hashValue += currentFourBytes;
    }
    startIndex += 4;
}
while(currentFourBytes!=0);
return hashValue;
}


static int GetNextBytes(int startIndex, string str)
{
    int currentFourBytes = 0;

    currentFourBytes += GetByte(str, startIndex);
    currentFourBytes += GetByte(str, startIndex+1)<<8;
    currentFourBytes += GetByte(str, startIndex + 2) << 16;
    currentFourBytes += GetByte(str, startIndex + 3) << 24;
    return currentFourBytes;    
}

static int GetByte(string str, int index)
{
    if(index<str.Length)
    {
        return (int)str[index];
    }
    return 0;
}