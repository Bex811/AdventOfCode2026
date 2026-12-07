using System.Reflection.Metadata.Ecma335;

string program1 = "gbvbgrrrbvvrggrrrrborrbgooboooooborgbbborgbrvoobrovbobbrvobvvbvbvobrbbrrvrobrvrborbbvrrgvvvgrrbvbrbvoobrbbgrvrrbbrrrrobbvbbbbvgbrvrgbrobbvrbbrrrrbrvbrbbrogbbbvrbrvbgrrrgrobrgrrvvbvrbbrobobroobovrrggorbrbobbbrgbvbrrrbrrrvgbrvbggbrbrrorbrbbbbrbbvgrobooborvrbogbrvovbgvvbbbbvbbrrbbbgvbggobrgoobbovbbrrgrvvrroobbgbvbrovbgvvbbrrovbrvrgrrbbroboobbogbrgbobvrrbbrrrrbbrvbogvobbvbgvbborvorborrrrbvrrborbbbgbbvobobobvbvgrrbbgvroogbbovvrvoooogrgrbbgbrbgggbrorbrorrbbovbvbrrbgrbrgobboobgororboorbrvrobvgbrbbvorbgbrrgbgvvrobrrrgbvrrbvogbvoobbvbobvvobgvrbbbobovrbvbgrrbbborrrrgorrrvogrrobrgvrbbobbgbgbrrrrvvggoborrbbrrgbbbrvbbbobrrbgovbgbrgrbrobvorbovbgobrvgbbvorrvobbgvbrrogggrrbggbbbrbobbvorbborrvrgbgbbgobbogbbrrvbrrbrbbogrbvoobrrbbbrorbbbgobrgobogbrgboroogrgorrbbbggbroorrbggbrrorrvbgvrbbbrobbbrbbgrbbvrrgrbbvrborobgrobrovgggrbboorrvrvrrrvoogbobbogrrrorrrbvrboorvgbbrbrboroorrggorovvvobbgorrrbbbgbrbvbrooorbbgrbvooorvbvovo";
string waypoints = "roygbv";
char[] waypointArray = waypoints.ToCharArray();
int initialPosition = 1;

// int currentPosition = initialPosition;

//Aufgabe 1: Finde heraus wie viele Schritte der Roboter mit seinem Programm geht.
//Aufgabe 2: Formatiere den gegebenen Programmcode so um, dass der Roboter eine möglichst weite Strecke zurück legt.

/**
- Mache aus den waypoints ein charArray
- Mache aus dem Programm ein char array
- Schaue auf welcher Farbe der Roboter aktuell steht und welcher Platz das ist als nummer
- Schaue wo der Roboter hin muss, anhand seines Programms und welche nummer diese Farbe innerhalb der waypoints hat
- Errechne die differenz zwischen diesen zwei punkten => Das Ergebnis ist die Anzahl der Schritte
- Addier die Schritte
*/


int maxSteps = waypointArray.Length;

int CalculateSteps(int position, int destination)
{
    int gap;
    int steps;
    if (destination < position)
    {
        gap = position - destination;
        steps = maxSteps - gap;
        return steps;
    }
    else if (destination == position)
    {
        steps = maxSteps;
        return steps;
    }
    else
    {
        steps = destination - position;
        return steps;
    }

}

void GetTotalSteps(string program, int currentPosition)
{
    char[] programmArray = program.ToCharArray();
    int stepCount = 0;
    for (int i = 0; i < programmArray.Length; i++)
    {
        char destinationChar = programmArray[i];
        int destinationInt = Array.IndexOf(waypointArray, destinationChar) + 1;


        if (i == 0)
        {
            stepCount += CalculateSteps(initialPosition, destinationInt);
            currentPosition = destinationInt;

        }
        else
        {
            stepCount += CalculateSteps(currentPosition, destinationInt);
            currentPosition = destinationInt;
        }
    }
    Console.WriteLine(stepCount);
}

GetTotalSteps(program1, initialPosition);



/**
- Sortiere den Code so, dass der Roboter eine möglichst weite Strecke läuft
- Buchstaben sortieren / Gruppieren
- Finde die Gruppe mit den Feldern, die am weitesten weg sind
- Zähle die Steps, die der Roboter geht.
*/
static string RearrangeProgram(string program, string order)
{
    string newProgram = new string(program.OrderBy(v => order.IndexOf(v)).ToArray());
    return newProgram;
}

string program2 = RearrangeProgram(program1, "rvbgyo");
GetTotalSteps(program2, initialPosition);



