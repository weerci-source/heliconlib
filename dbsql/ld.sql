-- Script Date: 23.05.2019 4:42  - ErikEJ.SqlCeScripting version 3.5.2.80
-- Database information:
-- Database: C:\Users\weerc\Documents\LiteGeneLib\LiteGL\ld
-- ServerVersion: 3.24.0
-- DatabaseSize: 56 KB
-- Created: 16.05.2019 16:00

-- User Table information:
-- Number of tables: 2
-- ALLELE: -1 row(s)
-- LOCUS: -1 row(s)

SELECT 3;
PRAGMA foreign_keys=ON;
BEGIN TRANSACTION;
CREATE TABLE [locus] (
  	[id] INTEGER PRIMARY KEY AUTOINCREMENT
	,[name] text NOT NULL
	,[is_calc] integer DEFAULT 0 NOT NULL
	,[ord] integer DEFAULT 0 NOT NULL
	,unique (name)
	,unique (ord)
	,check(is_calc in (0,1))
);

CREATE TABLE [allele] (
 	[id] integer PRIMARY KEY 
	,[name] text NOT NULL
	,[freq] numeric(15,4) NOT NULL
	,[locus_Id] integer NOT NULL references locus(id) on delete cascade
	,unique (name, locus_id)
);

CREATE TABLE RESOURCE (
    NAME        text not null,
    "VALUE"     text not null,
    CULTURE_ID  integer not null references culture(id) on delete cascade,
    unique(name, culture_id)
);

CREATE TABLE SETTING (
    ID       INTEGER NOT NULL primary key,
    NAME     text NOT NULL,
    PSWD     text,
    TXTBLOB  text,
    unique(name)
);

create table lvl (
	locusid integer
	,LOCUSNAME text
	,ALLELENAME text
	,FREQ numeric(15,4)
);

CREATE TABLE PROFILETYPE (
       ID integer primary key autoincrement
       ,NAME text not null
       ,CONST_ID text not null
);

create table filestruct(
	id integer primary key autoincrement
	,name text not null
	,linestart integer not null
	,separator text not null
	,listposition text not null
	,filedesc text not null
	,unique(name)
);

create table profile(
	id text primary key
	,name text not null
	,TypeId integer not null references profiletype(id) on delete cascade
);

CREATE TABLE SYNONYM (
    ID        INTEGER NOT NULL primary key,
    NAME      text not null,
    LOCUS_ID  INTEGER NOT NULL references locus(id) on delete cascade
);


create table profileallele(
	profile_id text not null references profile(id) on delete cascade
	,allele_id integer not null references allele(id) on delete cascade
	,primary key(profile_id, allele_id)
);

CREATE VIEW LOCUS_ALLELE_VIEW(ID,NAME,ORD,IS_CALC,ALLELE_ID,ALLELE_NAME,FREQ) 
AS 
	select l.id, l.name, l.ord, l.is_calc, a.id, a.name, a.freq from locus l 
	left join allele a on a.locus_id = l.id;

CREATE TRIGGER ai_locus after insert on locus
when (new.ord = 0)
begin
     update locus set ord = new.id where id = new.id;
end;

CREATE TRIGGER au_locus after update of ord on locus
when (new.ord <> old.ord) and (new.ord <> 0)
begin
     update locus set ord = old.ord where ord = 0;
end;

CREATE TRIGGER bu_locus before update of ord on locus
when (new.ord <> old.ord) and (new.ord <> 0) and ((select count() from locus where ord = 0) = 0)
begin
     update locus set ord = 0 where id = (select id from locus where ord = new.ord);
end;

CREATE VIEW LA_SYN(
    ID,
    NAME,
    ORD,
    IS_CALC,
    ALLELE_ID,
    ALLELE_NAME,
    FREQ,
    SNAME)
AS
select l.id, l.name, l.ord, l.is_calc, l.allele_id, l.allele_name, l.freq, l.name as sname from  locus_allele_view l
union
select l.id, l.name, l.ord, l.is_calc, l.allele_id, l.allele_name, l.freq, s.name as sname from  locus_allele_view l
join synonym s on s.locus_id = l.id
;

CREATE VIEW PROFILE_VIEW(
    ID,
    NAME,
    TYPEID,
    ALLELE_ID,
    ALLELE_NAME,
    FREQ,
    LOCUS_ID,
    LOCUS_NAME,
    ORD,
    IS_CALC)
AS
SELECT p.id,
       p.Name,
       p.TypeId,
       a.Id                        allele_id,
       a.Name                      allele_name,
       a.Freq,
       l.Id                        locus_id,
       l.Name                      locus_name,
       l.Ord,
       l.Is_Calc
FROM   Profile                  AS p
       LEFT JOIN ProfileType    AS pt
            ON  pt.Id = p.TypeId
       LEFT JOIN ProfileAllele  AS pa
            ON  pa.Profile_Id = p.Id
       LEFT JOIN Allele         AS a
            ON  a.Id = pa.Allele_Id
       LEFT JOIN Locus          AS l
            ON  l.Id = a.Locus_Id
ORDER BY p.Id, l.id;

CREATE TABLE DB (
    ID  INTEGER NOT NULL primary key
);

CREATE TABLE GROUP_TABLE (
    ID    integer not null primary key,
    NAME  text
);

CREATE TABLE COPY_TABLE (
    NAME      text not null primary key,
    ORD_ID    INTEGER NOT NULL,
    GROUP_ID  INTEGER NOT NULL references group_table(id) on delete cascade,
    VER_ID    INTEGER NOT NULL references db(id) on delete cascade,
    GEN       text
);

CREATE TABLE CULTURE (
    ID    integer not null primary key,
    NAME  text
);

COMMIT;

