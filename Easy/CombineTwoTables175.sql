-- resolução do exercicio 175. Combine Two Tables

Select p.lastName,p.firstName,a.city,a.state from Person p left join Address a on a.personId = p.personId; 
