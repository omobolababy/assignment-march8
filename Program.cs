using System.ComponentModel.Design;

/*bool paidfees = true;
bool hasIdcard = true;
bool hasdoneMatric = false;
bool isCitizen = false;

if ((paidfees && hasIdcard) || (hasdoneMatric || isCitizen))
{
    Console.WriteLine("Student cleared");
}
else
{
    Console.WriteLine("Student not cleared");
}*/

// for the first bracket, the output is true because they both have true value, and the other part which says OR have a false output but since the first value says TRUE then the final  output is True which is "student has been cleared"

////////////////////////2
/*bool hasdoneRegisteration = true;
bool haspaidfees = false;
bool hasIdcard = true;
bool isCitizen = false;

if (hasdoneRegisteration && haspaidfees || isCitizen && hasIdcard)
{
    Console.WriteLine("access approved");
}
else
{
    Console.WriteLine("access denied");
}*/
// the output is ACCESS DENIED because the value of each side is FALSE

//////////////// 3

/*int score = 45;
if ( score >= 80)
{
    Console.WriteLine("Grade A");
}
else if ( score >= 60)
{
    Console.WriteLine("Grade B");
}
else if ( score >= 50 && score < 60)
{
    Console.WriteLine("Fail");
}*/
// this didn't give an output because the command didn't go lower than 50

/*int score = 55;
if ( score >= 80)
{
    Console.WriteLine("Grade A");
}
else if ( score >= 60)
{
    Console.WriteLine("Grade B");
}
else if ( score >= 50 && score < 60)
{
    Console.WriteLine("Fail");
}*/
// this output is FAIL because the score is less than 60

/*int score = 65;
if ( score >= 80)
{
    Console.WriteLine("Grade A");
}
else if ( score >= 60)
{
    Console.WriteLine("Grade B");
}
else if ( score >= 50 && score < 60)
{
    Console.WriteLine("Fail");
}*/
// the output here is GRADE B because score is greater than 60

/*int score = 85;
if ( score >= 80)
{
    Console.WriteLine("Grade A");
}
else if ( score >= 60)
{
    Console.WriteLine("Grade B");
}
else if ( score >= 50 && score < 60)
{
    Console.WriteLine("Fail");
}*/
// the output is GRADE A because it is greater than 80

////////////// 4

/*bool paidFees = true;
bool hasIdcard = true;
bool isStaff = false;
bool bookReserved = false;
if (paidFees && hasIdcard || isStaff && bookReserved)
{
    Console.WriteLine("can borrow book");
}
else
{
    Console.WriteLine("can't borrow book");
}*/
// the output is CAN BORROW BOOK because it is a true value

/*bool paidfees = true;
bool hasidcard = true;
bool hasdonematric = false;
bool hasdoneregisteration =  false;
bool isCitizen = false;

if (paidfees && hasidcard && hasdonematric || hasdoneregisteration || isCitizen && hasidcard)
{
    Console.WriteLine("student is verified");
}
else
{
    Console.WriteLine("student is not verified");
}*/
// The output is STUDENT IS NOT VERIFIED because the value is FALSE

bool paidfees = true;
bool hasidcard = true;
bool hasdonematric = false;
bool hasdoneregisteration =  false;
bool isCitizen = false;

if (paidfees && hasidcard && (hasdonematric || hasdoneregisteration) || isCitizen && hasidcard)
{
    Console.WriteLine("student is verified");
}
else
{
    Console.WriteLine("student is not verified");
}

// the output is STUDENT NOT VERIFIED because the output is false