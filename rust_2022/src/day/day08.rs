use std::collections::HashMap;

pub fn part_1(input: String) -> u64
{
    let lines = input.lines();
    let mut map: HashMap<(usize,usize), u8> = HashMap::new();
    let mut sum: u64 = 0;
    let mut dim_y = 0;
    let mut dim_x = 0;
    for (y,line) in lines.enumerate()
    {
        dim_y += 1;
        for (x, byte) in line.as_bytes().iter().enumerate()
        {
            map.insert((x, y),*byte);
            dim_x += 1;
        }
    }
    sum
}