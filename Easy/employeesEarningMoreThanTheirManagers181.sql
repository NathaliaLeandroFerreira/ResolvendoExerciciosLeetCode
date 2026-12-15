--solução 1 do problema 181 do LeeCode - employees Earning More Than Their Managers
select name as Employee from Employee e where salary > (select salary from Employee where id = e.managerId);

--solução 2 do problema 181 do LeeCode - employees Earning More Than Their Managers
select e.name as Employee from Employee e INNER JOIN Employee g where e.salary > (select g.salary where g.id = e.managerId);
