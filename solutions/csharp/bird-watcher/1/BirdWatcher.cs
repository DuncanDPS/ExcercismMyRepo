class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
      return new [] {0,2,5,3,7,8,4};
    }

    public int Today()
    {
        return birdsPerDay[birdsPerDay.Length-1];
    }

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Length - 1]+= 1;
    }

    public bool HasDayWithoutBirds()
    {
        foreach(int dia in birdsPerDay){
            if(dia == 0){
                return true;
            }
        }
        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int totalSum = 0;
        for(int i=0; i<numberOfDays; i++){
            totalSum += birdsPerDay[i];
        }
        return totalSum;
    }

    public int BusyDays()
    {
        int diasOcupados = 0;
        foreach(int item in birdsPerDay){
            if(item >= 5){
                diasOcupados++;
            }
        }
        return diasOcupados;
    }
}
