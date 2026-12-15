--solução do problema 181 do LeeCode - employees Earning More Than Their Managers

select name as Employee from Employee e where salary > (select salary from Employee where id = e.managerId);
