CREATE OR REPLACE PACKAGE PKG_SIGA_CURSO AS
    /*
    CRUD da entidade CURSO (tabela SIGA_CURSO).

    Codigos de erro customizados:
      -20001 : Curso nao encontrado
      -20002 : Ja existe um curso cadastrado com esse nome
      -20003 : Um curso nao pode ser pre-requisito de si mesmo
      -20004 : O curso informado como pre-requisito nao existe
      -20005 : Nao e possivel excluir o curso pois existem turmas/dependentes vinculados
    */

    PROCEDURE SP_INSERT(
        P_NOM_CURSO             IN  SIGA_CURSO.NOM_CURSO%TYPE,
        P_DSC_CURSO             IN  SIGA_CURSO.DSC_CURSO%TYPE,
        P_ID_CURSO_PREREQUISITO IN  SIGA_CURSO.ID_CURSO_PREREQUISITO%TYPE DEFAULT NULL,
        P_ID                    OUT SIGA_CURSO.ID%TYPE
    );

    PROCEDURE SP_UPDATE(
        P_ID                    IN SIGA_CURSO.ID%TYPE,
        P_NOM_CURSO             IN SIGA_CURSO.NOM_CURSO%TYPE,
        P_DSC_CURSO             IN SIGA_CURSO.DSC_CURSO%TYPE,
        P_ID_CURSO_PREREQUISITO IN SIGA_CURSO.ID_CURSO_PREREQUISITO%TYPE DEFAULT NULL
    );

    PROCEDURE SP_DELETE(P_ID IN SIGA_CURSO.ID%TYPE);

    PROCEDURE SP_SELECT(P_ID IN SIGA_CURSO.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR);

    PROCEDURE SP_LIST(P_CURSOR OUT SYS_REFCURSOR);

END PKG_SIGA_CURSO;
/

CREATE OR REPLACE PACKAGE BODY PKG_SIGA_CURSO AS

    FUNCTION FN_EXISTE(P_ID IN SIGA_CURSO.ID%TYPE) RETURN BOOLEAN IS
        V_QTD NUMBER;
    BEGIN
        SELECT COUNT(*) INTO V_QTD FROM SIGA_CURSO WHERE ID = P_ID;
        RETURN V_QTD > 0;
    END FN_EXISTE;

    -- ------------------------------------------------------------
    PROCEDURE SP_INSERT(
        P_NOM_CURSO             IN  SIGA_CURSO.NOM_CURSO%TYPE,
        P_DSC_CURSO             IN  SIGA_CURSO.DSC_CURSO%TYPE,
        P_ID_CURSO_PREREQUISITO IN  SIGA_CURSO.ID_CURSO_PREREQUISITO%TYPE DEFAULT NULL,
        P_ID                    OUT SIGA_CURSO.ID%TYPE
    ) IS
    BEGIN
        IF P_ID_CURSO_PREREQUISITO IS NOT NULL
           AND NOT FN_EXISTE(P_ID_CURSO_PREREQUISITO) THEN
            RAISE_APPLICATION_ERROR(-20004, 'O curso informado como pre-requisito nao existe.');
        END IF;

        INSERT INTO SIGA_CURSO (NOM_CURSO, DSC_CURSO, ID_CURSO_PREREQUISITO)
        VALUES (P_NOM_CURSO, P_DSC_CURSO, P_ID_CURSO_PREREQUISITO)
        RETURNING ID INTO P_ID;
        INSERT INTO SIGA_CURSO(NOM_CURSO, DSC_CURSO, IND_LISTA_ESPERA, ID_CURSO_ORIGEM)
        VALUES('Lista de Espera - ' || SUBSTR(P_NOM_CURSO,1,105) || ' #' || P_ID, 'Lista de espera do curso ' || SUBSTR(P_NOM_CURSO,1,300), 'S', P_ID);

    EXCEPTION
        WHEN DUP_VAL_ON_INDEX THEN
            RAISE_APPLICATION_ERROR(-20002, 'Ja existe um curso cadastrado com o nome "' || P_NOM_CURSO || '".');
    END SP_INSERT;

    -- ------------------------------------------------------------
    PROCEDURE SP_UPDATE(
        P_ID                    IN SIGA_CURSO.ID%TYPE,
        P_NOM_CURSO             IN SIGA_CURSO.NOM_CURSO%TYPE,
        P_DSC_CURSO             IN SIGA_CURSO.DSC_CURSO%TYPE,
        P_ID_CURSO_PREREQUISITO IN SIGA_CURSO.ID_CURSO_PREREQUISITO%TYPE DEFAULT NULL
    ) IS
    BEGIN
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20001, 'Curso nao encontrado para o ID informado: ' || P_ID);
        END IF;

        IF P_ID_CURSO_PREREQUISITO IS NOT NULL THEN
            IF P_ID_CURSO_PREREQUISITO = P_ID THEN
                RAISE_APPLICATION_ERROR(-20003, 'Um curso nao pode ser pre-requisito de si mesmo.');
            END IF;

            IF NOT FN_EXISTE(P_ID_CURSO_PREREQUISITO) THEN
                RAISE_APPLICATION_ERROR(-20004, 'O curso informado como pre-requisito nao existe.');
            END IF;
        END IF;

        UPDATE SIGA_CURSO
           SET NOM_CURSO             = P_NOM_CURSO,
               DSC_CURSO             = P_DSC_CURSO,
               ID_CURSO_PREREQUISITO = P_ID_CURSO_PREREQUISITO
         WHERE ID = P_ID AND IND_LISTA_ESPERA = 'N';
        UPDATE SIGA_CURSO SET NOM_CURSO='Lista de Espera - ' || SUBSTR(P_NOM_CURSO,1,105) || ' #' || P_ID, DSC_CURSO = 'Lista de espera do curso ' || SUBSTR(P_NOM_CURSO,1,300)
         WHERE ID_CURSO_ORIGEM = P_ID AND IND_LISTA_ESPERA = 'S';

    EXCEPTION
        WHEN DUP_VAL_ON_INDEX THEN
            RAISE_APPLICATION_ERROR(-20002, 'Ja existe um curso cadastrado com o nome "' || P_NOM_CURSO || '".');
    END SP_UPDATE;

    -- ------------------------------------------------------------
    PROCEDURE SP_DELETE(P_ID IN SIGA_CURSO.ID%TYPE) IS
        E_CHILD_RECORD_FOUND EXCEPTION;
        PRAGMA EXCEPTION_INIT(E_CHILD_RECORD_FOUND, -2292);
    BEGIN
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20001, 'Curso nao encontrado para o ID informado: ' || P_ID);
        END IF;

        DELETE FROM SIGA_CURSO WHERE ID_CURSO_ORIGEM = P_ID AND IND_LISTA_ESPERA = 'S';
        DELETE FROM SIGA_CURSO WHERE ID = P_ID;

    EXCEPTION
        WHEN E_CHILD_RECORD_FOUND THEN
            RAISE_APPLICATION_ERROR(-20005, 'Nao e possivel excluir o curso pois existem turmas ou cursos dependentes vinculados a ele.');
    END SP_DELETE;

    -- ------------------------------------------------------------
    PROCEDURE SP_SELECT(P_ID IN SIGA_CURSO.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR) IS
    BEGIN
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20001, 'Curso nao encontrado para o ID informado: ' || P_ID);
        END IF;

        OPEN P_CURSOR FOR
            SELECT ID, NOM_CURSO, DSC_CURSO, ID_CURSO_PREREQUISITO
              FROM SIGA_CURSO
             WHERE ID = P_ID AND IND_LISTA_ESPERA='N';
    END SP_SELECT;

    -- ------------------------------------------------------------
    PROCEDURE SP_LIST(P_CURSOR OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN P_CURSOR FOR
            SELECT ID, NOM_CURSO, DSC_CURSO, ID_CURSO_PREREQUISITO
              FROM SIGA_CURSO WHERE IND_LISTA_ESPERA='N'
             ORDER BY NOM_CURSO;
    END SP_LIST;

END PKG_SIGA_CURSO;
/
