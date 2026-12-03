CREATE OR REPLACE PACKAGE PKG_SIGA_CURSO_AULA AS
    /*
    CRUD da entidade AULA (tabela SIGA_CURSO_AULA).

    Codigos de erro customizados:
      -20301 : Aula nao encontrada
      -20302 : A turma informada nao existe
      -20303 : O horario de fim deve ser maior que o horario de inicio
      -20304 : Ja existe uma aula com horario conflitante para esta turma
    */

    PROCEDURE SP_INSERT(
        P_ID_TURMA    IN  SIGA_CURSO_AULA.ID_TURMA%TYPE,
        P_HORA_INICIO IN  SIGA_CURSO_AULA.HORA_INICIO%TYPE,
        P_HORA_FIM    IN  SIGA_CURSO_AULA.HORA_FIM%TYPE,
        P_ID          OUT SIGA_CURSO_AULA.ID%TYPE
    );

    PROCEDURE SP_UPDATE(
        P_ID          IN SIGA_CURSO_AULA.ID%TYPE,
        P_HORA_INICIO IN SIGA_CURSO_AULA.HORA_INICIO%TYPE,
        P_HORA_FIM    IN SIGA_CURSO_AULA.HORA_FIM%TYPE
    );

    PROCEDURE SP_DELETE(P_ID IN SIGA_CURSO_AULA.ID%TYPE);

    PROCEDURE SP_SELECT(P_ID IN SIGA_CURSO_AULA.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR);

    PROCEDURE SP_LIST_BY_TURMA(
        P_ID_TURMA IN  SIGA_CURSO_AULA.ID_TURMA%TYPE,
        P_CURSOR   OUT SYS_REFCURSOR
    );

END PKG_SIGA_CURSO_AULA;
/

CREATE OR REPLACE PACKAGE BODY PKG_SIGA_CURSO_AULA AS

    FUNCTION FN_EXISTE(P_ID IN SIGA_CURSO_AULA.ID%TYPE) RETURN BOOLEAN IS
        V_QTD NUMBER;
    BEGIN
        SELECT COUNT(*) INTO V_QTD FROM SIGA_CURSO_AULA WHERE ID = P_ID;
        RETURN V_QTD > 0;
    END FN_EXISTE;

    -- ------------------------------------------------------------
    FUNCTION FN_EXISTE_CONFLITO(
        P_ID_TURMA    IN SIGA_CURSO_AULA.ID_TURMA%TYPE,
        P_HORA_INICIO IN SIGA_CURSO_AULA.HORA_INICIO%TYPE,
        P_HORA_FIM    IN SIGA_CURSO_AULA.HORA_FIM%TYPE,
        P_ID_IGNORAR  IN SIGA_CURSO_AULA.ID%TYPE DEFAULT NULL
    ) RETURN BOOLEAN IS
        V_QTD NUMBER;
    BEGIN
        SELECT COUNT(*) INTO V_QTD
          FROM SIGA_CURSO_AULA
         WHERE ID_TURMA = P_ID_TURMA
           AND (P_ID_IGNORAR IS NULL OR ID != P_ID_IGNORAR)
           AND HORA_INICIO < P_HORA_FIM
           AND HORA_FIM    > P_HORA_INICIO;

        RETURN V_QTD > 0;
    END FN_EXISTE_CONFLITO;

    -- ------------------------------------------------------------
    PROCEDURE SP_INSERT(
        P_ID_TURMA    IN  SIGA_CURSO_AULA.ID_TURMA%TYPE,
        P_HORA_INICIO IN  SIGA_CURSO_AULA.HORA_INICIO%TYPE,
        P_HORA_FIM    IN  SIGA_CURSO_AULA.HORA_FIM%TYPE,
        P_ID          OUT SIGA_CURSO_AULA.ID%TYPE
    ) IS
        V_QTD_TURMA NUMBER;
        V_CANCELADA CHAR(1);
    BEGIN
        BEGIN
            SELECT IND_CANCELADA INTO V_CANCELADA FROM SIGA_CURSO_TURMA
             WHERE ID=P_ID_TURMA FOR UPDATE;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(-20302,'A turma informada nao existe.');
        END;
        IF V_CANCELADA='S' THEN
            RAISE_APPLICATION_ERROR(-20306,'Turma cancelada nao aceita alteracoes de aulas.');
        END IF;

        SELECT COUNT(*) INTO V_QTD_TURMA FROM SIGA_CURSO_PRESENCA P
          JOIN SIGA_CURSO_AULA A ON A.ID=P.ID_AULA WHERE A.ID_TURMA=P_ID_TURMA;
        IF V_QTD_TURMA>0 THEN RAISE_APPLICATION_ERROR(-20305,'Aulas bloqueadas apos lancamento de presenca.');
        END IF;
        IF P_HORA_FIM <= P_HORA_INICIO THEN
            RAISE_APPLICATION_ERROR(-20303, 'O horario de fim deve ser maior que o horario de inicio.');
        END IF;

        IF FN_EXISTE_CONFLITO(P_ID_TURMA, P_HORA_INICIO, P_HORA_FIM) THEN
            RAISE_APPLICATION_ERROR(-20304, 'Ja existe uma aula cadastrada com horario conflitante para esta turma.');
        END IF;

        INSERT INTO SIGA_CURSO_AULA (ID_TURMA, HORA_INICIO, HORA_FIM)
        VALUES (P_ID_TURMA, P_HORA_INICIO, P_HORA_FIM)
        RETURNING ID INTO P_ID;
    END SP_INSERT;

    -- ------------------------------------------------------------
    PROCEDURE SP_UPDATE(
        P_ID          IN SIGA_CURSO_AULA.ID%TYPE,
        P_HORA_INICIO IN SIGA_CURSO_AULA.HORA_INICIO%TYPE,
        P_HORA_FIM    IN SIGA_CURSO_AULA.HORA_FIM%TYPE
    ) IS
        V_ID_TURMA SIGA_CURSO_AULA.ID_TURMA%TYPE;
        V_CANCELADA CHAR(1);
    BEGIN
        BEGIN
            SELECT ID_TURMA INTO V_ID_TURMA
              FROM SIGA_CURSO_AULA
             WHERE ID = P_ID;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                RAISE_APPLICATION_ERROR(-20301, 'Aula nao encontrada para o ID informado: ' || P_ID);
        END;

        SELECT IND_CANCELADA INTO V_CANCELADA FROM SIGA_CURSO_TURMA
         WHERE ID=V_ID_TURMA FOR UPDATE;
        IF V_CANCELADA='S' THEN
            RAISE_APPLICATION_ERROR(-20306,'Turma cancelada nao aceita alteracoes de aulas.');
        END IF;
        DECLARE V_QTD NUMBER;
        BEGIN
            SELECT COUNT(*) INTO V_QTD FROM SIGA_CURSO_PRESENCA P
          JOIN SIGA_CURSO_AULA A ON A.ID=P.ID_AULA WHERE A.ID_TURMA=V_ID_TURMA;
          IF V_QTD>0 THEN RAISE_APPLICATION_ERROR(-20305,'Aulas bloqueadas apos lancamento de presenca.');
          END IF;
        END;
        IF P_HORA_FIM <= P_HORA_INICIO THEN
            RAISE_APPLICATION_ERROR(-20303, 'O horario de fim deve ser maior que o horario de inicio.');
        END IF;

        IF FN_EXISTE_CONFLITO(V_ID_TURMA, P_HORA_INICIO, P_HORA_FIM, P_ID) THEN
            RAISE_APPLICATION_ERROR(-20304, 'Ja existe uma aula cadastrada com horario conflitante para esta turma.');
        END IF;

        UPDATE SIGA_CURSO_AULA
           SET HORA_INICIO = P_HORA_INICIO,
               HORA_FIM    = P_HORA_FIM
         WHERE ID = P_ID;
    END SP_UPDATE;

    -- ------------------------------------------------------------
    PROCEDURE SP_DELETE(P_ID IN SIGA_CURSO_AULA.ID%TYPE) IS
        V_ID_TURMA SIGA_CURSO_AULA.ID_TURMA%TYPE;
        V_QTD NUMBER;
        V_CANCELADA CHAR(1);
    BEGIN
        -- Impede mudar o total de aulas após qualquer baixa de presença na turma.
        BEGIN
            SELECT ID_TURMA INTO V_ID_TURMA
              FROM SIGA_CURSO_AULA
             WHERE ID = P_ID FOR UPDATE;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                RAISE_APPLICATION_ERROR(-20301, 'Aula nao encontrada para o ID informado: ' || P_ID);
        END;

        SELECT IND_CANCELADA INTO V_CANCELADA FROM SIGA_CURSO_TURMA
         WHERE ID=V_ID_TURMA FOR UPDATE;
        IF V_CANCELADA='S' THEN
            RAISE_APPLICATION_ERROR(-20306,'Turma cancelada nao aceita alteracoes de aulas.');
        END IF;
        SELECT COUNT(*) INTO V_QTD
          FROM SIGA_CURSO_PRESENCA P
          JOIN SIGA_CURSO_AULA A ON A.ID = P.ID_AULA
         WHERE A.ID_TURMA = V_ID_TURMA;
        IF V_QTD > 0 THEN
            RAISE_APPLICATION_ERROR(-20305, 'Aulas da turma bloqueadas apos lancamento de presenca.');
        END IF;

        DELETE FROM SIGA_CURSO_AULA WHERE ID = P_ID;
    END SP_DELETE;

    -- ------------------------------------------------------------
    PROCEDURE SP_SELECT(P_ID IN SIGA_CURSO_AULA.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR) IS
    BEGIN
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20301, 'Aula nao encontrada para o ID informado: ' || P_ID);
        END IF;

        OPEN P_CURSOR FOR
            SELECT ID, ID_TURMA, HORA_INICIO, HORA_FIM,
                   CASE WHEN HORA_INICIO>SYSDATE THEN 'S' ELSE 'N' END IND_FUTURA,
                   CASE WHEN HORA_FIM<=SYSDATE THEN 'S' ELSE 'N' END IND_ENCERRADA
              FROM SIGA_CURSO_AULA
             WHERE ID = P_ID;
    END SP_SELECT;

    -- ------------------------------------------------------------
    PROCEDURE SP_LIST_BY_TURMA(
        P_ID_TURMA IN  SIGA_CURSO_AULA.ID_TURMA%TYPE,
        P_CURSOR   OUT SYS_REFCURSOR
    ) IS
    BEGIN
        OPEN P_CURSOR FOR
            SELECT ID, ID_TURMA, HORA_INICIO, HORA_FIM,
                   CASE WHEN HORA_FIM <= SYSDATE THEN 'S' ELSE 'N' END IND_ENCERRADA
              FROM SIGA_CURSO_AULA
             WHERE ID_TURMA = P_ID_TURMA
             ORDER BY HORA_INICIO;
    END SP_LIST_BY_TURMA;

END PKG_SIGA_CURSO_AULA;
/
