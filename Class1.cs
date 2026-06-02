using System;

public class Student
{
	public int Mid;
	public int Final;

	public int Plus(int a,int b)
	{
		int temp;
		temp = a + b;
		return temp;
	}

	public Student(int m,int f)
	{
		Mid = m;
		Final = f;
	}

	public static Student operator+(Student a,Student b)
	{
		Student temp = new Student(0, 0);
		temp.Mid = (a.Mid + b.Mid);
		temp.Final=(a.Final + b.Final);
		return temp;
	}

}
