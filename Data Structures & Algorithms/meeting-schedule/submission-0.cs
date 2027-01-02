/**
 * Definition of Interval:
 * public class Interval {
 *     public int start, end;
 *     public Interval(int start, int end) {
 *         this.start = start;
 *         this.end = end;
 *     }
 * }
 */

public class Solution {
    public bool CanAttendMeetings(List<Interval> intervals) {
        intervals.Sort((a,b)=> a.start.CompareTo(b.start));
        int latestMax =-1;
        foreach(Interval intv in intervals)
        {
        if(intv.start < latestMax) return false;
        latestMax = intv.end;
        }
        return true; 
    }
}
