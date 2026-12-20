public class Solution {
    public void Rotate(int[][] matrix) {
        //A piwnheel :)
        (int x, int y) oldPointer = (0,0);
        (int x, int y) fPointer = ((matrix[0].Length-1), 0);
        (int x, int y) sPointer = ((matrix[0].Length-1), (matrix.Length-1));
        (int x, int y) tPointer = (0, (matrix.Length-1));
        //Pinwheel will divide the matrix in 4 territories for each one, they need to stay out of each other territory
        int padStart = 0, padEnd = 1;

        while(oldPointer.x < matrix[0].Length && oldPointer.y < matrix.Length){
            if(oldPointer.y >= matrix.Length/2) break;
            int tLeftVal = matrix[oldPointer.y][oldPointer.x];
            int tRighVal = matrix[fPointer.y][fPointer.x];
            int bRighVal = matrix[sPointer.y][sPointer.x];
            int bLeftVal = matrix[tPointer.y][tPointer.x];
            //Console.WriteLine($"Swapping {tLeftVal} - {tRighVal} - {bRighVal} - {bLeftVal}");           
            matrix[fPointer.y][fPointer.x] = tLeftVal;
            matrix[sPointer.y][sPointer.x] = tRighVal;
            matrix[tPointer.y][tPointer.x] = bRighVal;
            matrix[oldPointer.y][oldPointer.x] = bLeftVal;
            
            oldPointer.x++;
            fPointer.y++;
            sPointer.x--;
            tPointer.y--;

            if (oldPointer.x >= matrix[0].Length - padStart - 1){
                padStart++;
                padEnd++;
                oldPointer.y++;
                oldPointer.x = padStart;
                fPointer.x--;
                fPointer.y = padStart;
                sPointer.y--;
                sPointer.x =  matrix[0].Length - 1 - padStart;;
                tPointer.x++;
                tPointer.y =  matrix.Length - 1 - padStart;;
            }
        }
        
    }
}
