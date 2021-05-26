drop table copy_table;
drop table group_table;
drop procedure get_version;
drop table db;

CREATE TABLE DB (
    ID  INTEGER NOT NULL
);
ALTER TABLE DB ADD CONSTRAINT PK_DB PRIMARY KEY (ID);

CREATE TABLE GROUP_TABLE (
    ID    ID /* ID = INTEGER NOT NULL */,
    NAME  NAME /* NAME = VARCHAR(32) NOT NULL CHECK (VALUE  <> '') */
);
ALTER TABLE GROUP_TABLE ADD CONSTRAINT PK_GROUP_TABLE PRIMARY KEY (ID);

CREATE TABLE COPY_TABLE (
    NAME       NAME /* NAME = VARCHAR(32) NOT NULL CHECK (VALUE  <> '') */,
    ORD_ID     INTEGER NOT NULL,
    GROUP_ID   INTEGER NOT NULL,
    VER_ID     INTEGER NOT NULL,
    GEN		   VARCHAR(32) 
);
ALTER TABLE COPY_TABLE ADD CONSTRAINT PK_COPY_TABLE PRIMARY KEY (NAME);
ALTER TABLE COPY_TABLE ADD CONSTRAINT FK_COPY_TABLE_GROUP FOREIGN KEY (GROUP_ID) REFERENCES GROUP_TABLE (ID) ON DELETE CASCADE;
ALTER TABLE COPY_TABLE ADD CONSTRAINT FK_COPY_TABLE_DB FOREIGN KEY (VER_ID) REFERENCES DB (ID) ON DELETE CASCADE;

insert into db (id) values (0);

insert into group_table (id, name) values (1, 'LOCUSES and ALLELES');
insert into group_table (id, name) values (2, 'PROFILES');
insert into group_table (id, name) values (3, 'SYNONYMS');
insert into group_table (id, name) values (4, 'SETTINGS');

insert into copy_table (name, ord_id, group_id, ver_id, gen) values ('LOCUS', 0, 1, 0, 'GEN_LOCUS_ID');
insert into copy_table (name, ord_id, group_id, ver_id, gen) values ('ALLELE', 1, 1, 0, 'GEN_ALLELE_ID');
insert into copy_table (name, ord_id, group_id, ver_id, gen) values ('PROFILETYPE', 2, 2, 0, 'GEN_PROFILETYPE_ID');
insert into copy_table (name, ord_id, group_id, ver_id, gen) values ('PROFILE', 3, 2, 0, 'PROFILE_BI');
insert into copy_table (name, ord_id, group_id, ver_id) values ('PROFILEALLELE', 4, 2, 0);
insert into copy_table (name, ord_id, group_id, ver_id, gen) values ('SYNONYM', 5, 3, 0, 'SYNONYM_BI');
insert into copy_table (name, ord_id, group_id, ver_id) values ('SETTING', 6, 4, 0);

create or alter procedure get_version 
returns (
    out_version integer)
as
begin
  SELECT version FROM DB into :OUT_VERSION ;
end
