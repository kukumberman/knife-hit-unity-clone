using System.Collections;
using System.Collections.Generic;
using System;

[Serializable]
public class SerializedObstacle
{
    public string Type;
    public int Angle;

    public bool IsKnife()
	{
        return Type == "knife";
	}

    public bool IsApple()
	{
        return Type == "apple";
	}
}
