CREATE OR REPLACE PACKAGE PKG_SIGA_CURSO_TURMA AS
    /*
    CRUD da entidade TURMA (tabela SIGA_CURSO_TURMA) e consultas
    de disponibilidade de vagas, usadas pela PKG_SIGA_CURSO_INSCRICAO.

    Codigos de erro customizados:
      -20201 : Turma nao encontrada
      -20202 : O curso informado nao existe
      -20203 : A capacidade deve ser maior que zero
      -20204 : Formato invalido. Valores aceitos: PRESENCIAL, ONLINE
      -20205 : Nao e possivel excluir a turma pois existem aulas/inscricoes vinculadas
    */

    PROCEDURE SP_INSERT(
        P_ID_CURSO       IN  SIGA_CURSO_TURMA.ID_CURSO%TYPE,
        P_NUM_CAPACIDADE IN  SIGA_CURSO_TURMA.NUM_CAPACIDADE%TYPE,
        P_DSC_FORMATO    IN  SIGA_CURSO_TURMA.DSC_FORMATO%TYPE,
        P_ID             OUT SIGA_CURSO_TURMA.ID%TYPE
    );

    PROCEDURE SP_UPDATE(
        P_ID             IN SIGA_CURSO_TURMA.ID%TYPE,
        P_NUM_CAPACIDADE IN SIGA_CURSO_TURMA.NUM_CAPACIDADE%TYPE,
        P_DSC_FORMATO    IN SIGA_CURSO_TURMA.DSC_FORMATO%TYPE
    );

    PROCEDURE SP_DELETE(P_ID IN SIGA_CURSO_TURMA.ID%TYPE);
    PROCEDURE SP_CANCELAR(P_ID IN SIGA_CURSO_TURMA.ID%TYPE);
    PROCEDURE SP_EXCLUIR_OU_CANCELAR(P_ID IN SIGA_CURSO_TURMA.ID%TYPE, P_ACAO OUT VARCHAR2);

    PROCEDURE SP_SELECT(P_ID IN SIGA_CURSO_TURMA.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR);

    PROCEDURE SP_LIST_BY_COURSE(
        P_ID_CURSO IN  SIGA_CURSO_TURMA.ID_CURSO%TYPE,
        P_CURSOR   OUT SYS_REFCURSOR
    );

    PROCEDURE SP_LIST_ABERTAS_BY_COURSE(P_ID_CURSO IN SIGA_CURSO.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR);



END PKG_SIGA_CURSO_TURMA;
/

CREATE OR REPLACE PACKAGE BODY PKG_SIGA_CURSO_TURMA AS

    FUNCTION FN_EXISTE(P_ID IN SIGA_CURSO_TURMA.ID%TYPE) RETURN BOOLEAN IS
        V_QTD NUMBER;
    BEGIN
        SELECT COUNT(*) INTO V_QTD FROM SIGA_CURSO_TURMA WHERE ID = P_ID;
        RETURN V_QTD > 0;
    END FN_EXISTE;

    -- ------------------------------------------------------------
    PROCEDURE SP_INSERT(
        P_ID_CURSO       IN  SIGA_CURSO_TURMA.ID_CURSO%TYPE,
        P_NUM_CAPACIDADE IN  SIGA_CURSO_TURMA.NUM_CAPACIDADE%TYPE,
        P_DSC_FORMATO    IN  SIGA_CURSO_TURMA.DSC_FORMATO%TYPE,
        P_ID             OUT SIGA_CURSO_TURMA.ID%TYPE
    ) IS
        V_QTD_CURSO NUMBER;
    BEGIN
        SELECT COUNT(*) INTO V_QTD_CURSO FROM SIGA_CURSO WHERE ID=P_ID_CURSO AND IND_LISTA_ESPERA='N';
        IF V_QTD_CURSO = 0 THEN
            RAISE_APPLICATION_ERROR(-20202, 'O curso informado nao existe.');
        END IF;

        IF P_NUM_CAPACIDADE IS NULL OR P_NUM_CAPACIDADE <= 0 THEN
            RAISE_APPLICATION_ERROR(-20203, 'A capacidade deve ser maior que zero.');
        END IF;

        IF P_DSC_FORMATO NOT IN ('PRESENCIAL', 'ONLINE') THEN
            RAISE_APPLICATION_ERROR(-20204, 'Formato invalido. Valores aceitos: PRESENCIAL, ONLINE.');
        END IF;

        -- Não permitir turmas em cursos fantasmas.
        INSERT INTO SIGA_CURSO_TURMA (ID_CURSO, NUM_CAPACIDADE, DSC_FORMATO)
        VALUES (P_ID_CURSO, P_NUM_CAPACIDADE, P_DSC_FORMATO)
        RETURNING ID INTO P_ID;
    END SP_INSERT;

    -- ------------------------------------------------------------
    PROCEDURE SP_UPDATE(
        P_ID             IN SIGA_CURSO_TURMA.ID%TYPE,
        P_NUM_CAPACIDADE IN SIGA_CURSO_TURMA.NUM_CAPACIDADE%TYPE,
        P_DSC_FORMATO    IN SIGA_CURSO_TURMA.DSC_FORMATO%TYPE
    ) IS
        V_LOCK NUMBER;
        V_CANCELADA CHAR(1);
    BEGIN
        SELECT ID,IND_CANCELADA INTO V_LOCK,V_CANCELADA
          FROM SIGA_CURSO_TURMA WHERE ID=P_ID FOR UPDATE;
        IF V_CANCELADA='S' THEN
            RAISE_APPLICATION_ERROR(-20208,'Turma cancelada nao pode ser alterada.');
        END IF;
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20201, 'Turma nao encontrada para o ID informado: ' || P_ID);
        END IF;

        IF P_NUM_CAPACIDADE IS NULL OR P_NUM_CAPACIDADE <= 0 THEN
            RAISE_APPLICATION_ERROR(-20203, 'A capacidade deve ser maior que zero.');
        END IF;

        IF P_DSC_FORMATO NOT IN ('PRESENCIAL', 'ONLINE') THEN
            RAISE_APPLICATION_ERROR(-20204, 'Formato invalido. Valores aceitos: PRESENCIAL, ONLINE.');
        END IF;

        DECLARE V_INSCRITOS NUMBER;
        BEGIN
            SELECT COUNT(*) INTO V_INSCRITOS FROM SIGA_CURSO_INSCRICAO I
            JOIN SIGA_CURSO_STATUS S ON S.ID=I.ID_STATUS
            WHERE I.ID_TURMA=P_ID AND S.DSC_STATUS='CONFIRMADO';
          IF P_NUM_CAPACIDADE < V_INSCRITOS THEN
            RAISE_APPLICATION_ERROR(-20206,'Capacidade menor que matriculas confirmadas.');
          END IF;
        END;
        UPDATE SIGA_CURSO_TURMA
           SET NUM_CAPACIDADE = P_NUM_CAPACIDADE,
               DSC_FORMATO    = P_DSC_FORMATO
         WHERE ID = P_ID;
    END SP_UPDATE;

    -- ------------------------------------------------------------
    PROCEDURE SP_DELETE(P_ID IN SIGA_CURSO_TURMA.ID%TYPE) IS
        E_CHILD_RECORD_FOUND EXCEPTION;
        PRAGMA EXCEPTION_INIT(E_CHILD_RECORD_FOUND, -2292);
    BEGIN
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20201, 'Turma nao encontrada para o ID informado: ' || P_ID);
        END IF;

        DELETE FROM SIGA_CURSO_TURMA WHERE ID = P_ID;

    EXCEPTION
        WHEN E_CHILD_RECORD_FOUND THEN
            RAISE_APPLICATION_ERROR(-20205, 'Nao e possivel excluir a turma pois existem aulas ou inscricoes vinculadas a ela.');
    END SP_DELETE;

    -- Cancelamento logico preserva turma, aulas, presenca e historico de inscricoes.
    PROCEDURE SP_CANCELAR(P_ID IN SIGA_CURSO_TURMA.ID%TYPE) IS
        V_CANCELADA CHAR(1);
        V_CAN NUMBER;
        V_CONF NUMBER;
    BEGIN
        BEGIN
            SELECT IND_CANCELADA INTO V_CANCELADA FROM SIGA_CURSO_TURMA
             WHERE ID=P_ID FOR UPDATE;
        EXCEPTION
            WHEN NO_DATA_FOUND THEN
                RAISE_APPLICATION_ERROR(-20201,'Turma nao encontrada.');
        END;
        IF V_CANCELADA='S' THEN
            RAISE_APPLICATION_ERROR(-20209,'Turma ja cancelada.');
        END IF;
        SELECT ID INTO V_CAN FROM SIGA_CURSO_STATUS WHERE DSC_STATUS='CANCELADO';
        SELECT ID INTO V_CONF FROM SIGA_CURSO_STATUS WHERE DSC_STATUS='CONFIRMADO';
        UPDATE SIGA_CURSO_TURMA SET IND_CANCELADA='S' WHERE ID=P_ID;
        UPDATE SIGA_CURSO_INSCRICAO
           SET ID_STATUS=V_CAN,DSC_MOTIVO_STATUS='TURMA_CANCELADA'
         WHERE ID_TURMA=P_ID AND ID_STATUS=V_CONF;
        -- O chamador confirma/descarta a transacao como uma unica operacao.
    END SP_CANCELAR;

    -- Lixeira: a decisao ocorre sob lock na mesma transacao da alteracao.
    -- Turmas vinculadas nunca sao excluidas, mesmo quando inscricoes ja foram canceladas.
    PROCEDURE SP_EXCLUIR_OU_CANCELAR(P_ID IN SIGA_CURSO_TURMA.ID%TYPE, P_ACAO OUT VARCHAR2) IS
        V_CANCELADA CHAR(1);
        V_VINCULOS NUMBER;
    BEGIN
        BEGIN
            SELECT IND_CANCELADA INTO V_CANCELADA FROM SIGA_CURSO_TURMA
             WHERE ID=P_ID FOR UPDATE;
        EXCEPTION WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(-20201,'Turma nao encontrada.');
        END;
        IF V_CANCELADA='S' THEN
            RAISE_APPLICATION_ERROR(-20209,'Turma ja cancelada.');
        END IF;
        SELECT (SELECT COUNT(*) FROM SIGA_CURSO_AULA WHERE ID_TURMA=P_ID)
             + (SELECT COUNT(*) FROM SIGA_CURSO_INSCRICAO WHERE ID_TURMA=P_ID)
          INTO V_VINCULOS FROM DUAL;
        IF V_VINCULOS=0 THEN
            SP_DELETE(P_ID);
            P_ACAO:='EXCLUIDA';
        ELSE
            SP_CANCELAR(P_ID);
            P_ACAO:='CANCELADA';
        END IF;
    END SP_EXCLUIR_OU_CANCELAR;

    -- ------------------------------------------------------------
    PROCEDURE SP_SELECT(P_ID IN SIGA_CURSO_TURMA.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR) IS
    BEGIN
        IF NOT FN_EXISTE(P_ID) THEN
            RAISE_APPLICATION_ERROR(-20201, 'Turma nao encontrada para o ID informado: ' || P_ID);
        END IF;

        OPEN P_CURSOR FOR
            SELECT T.ID,T.ID_CURSO,T.NUM_CAPACIDADE,T.DSC_FORMATO,T.IND_CANCELADA,
                   A.ULTIMA_AULA,
                   CASE WHEN T.IND_CANCELADA='S' THEN 'Cancelada'
                        WHEN A.ULTIMA_AULA IS NULL THEN 'Rascunho'
                        WHEN A.ULTIMA_AULA<=SYSDATE THEN 'Finalizada'
                        WHEN A.PRIMEIRA_AULA<=SYSDATE THEN 'Em andamento'
                        ELSE 'Programada' END DSC_SITUACAO
              FROM SIGA_CURSO_TURMA T
              LEFT JOIN (SELECT ID_TURMA,MIN(HORA_INICIO) PRIMEIRA_AULA,
                                MAX(HORA_FIM) ULTIMA_AULA
                           FROM SIGA_CURSO_AULA GROUP BY ID_TURMA) A ON A.ID_TURMA=T.ID
             WHERE T.ID = P_ID;
    END SP_SELECT;

    -- ------------------------------------------------------------
    PROCEDURE SP_LIST_BY_COURSE(
        P_ID_CURSO IN  SIGA_CURSO_TURMA.ID_CURSO%TYPE,
        P_CURSOR   OUT SYS_REFCURSOR
    ) IS
    BEGIN
        OPEN P_CURSOR FOR
            SELECT T.ID,T.ID_CURSO,T.NUM_CAPACIDADE,T.DSC_FORMATO,T.IND_CANCELADA,
                   CASE WHEN A.ULTIMA_AULA IS NOT NULL
                          OR EXISTS (SELECT 1 FROM SIGA_CURSO_INSCRICAO I WHERE I.ID_TURMA=T.ID)
                        THEN 'S' ELSE 'N' END TEM_VINCULOS,
                   A.ULTIMA_AULA,
                   CASE WHEN T.IND_CANCELADA='S' THEN 'Cancelada'
                        WHEN A.ULTIMA_AULA IS NULL THEN 'Rascunho'
                        WHEN A.ULTIMA_AULA<=SYSDATE THEN 'Finalizada'
                        WHEN A.PRIMEIRA_AULA<=SYSDATE THEN 'Em andamento'
                        ELSE 'Programada' END DSC_SITUACAO
              FROM SIGA_CURSO_TURMA T
              LEFT JOIN (SELECT ID_TURMA,MIN(HORA_INICIO) PRIMEIRA_AULA,
                                MAX(HORA_FIM) ULTIMA_AULA
                           FROM SIGA_CURSO_AULA GROUP BY ID_TURMA) A ON A.ID_TURMA=T.ID
             WHERE T.ID_CURSO = P_ID_CURSO
             ORDER BY T.ID;
    END SP_LIST_BY_COURSE;

    -- ------------------------------------------------------------
    PROCEDURE SP_LIST_ABERTAS_BY_COURSE(P_ID_CURSO IN SIGA_CURSO.ID%TYPE, P_CURSOR OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN P_CURSOR FOR
        SELECT T.ID,MIN(A.HORA_INICIO) PRIMEIRA_AULA
        FROM SIGA_CURSO_TURMA T JOIN SIGA_CURSO_AULA A ON A.ID_TURMA=T.ID
        WHERE T.ID_CURSO=P_ID_CURSO AND T.IND_CANCELADA='N'
        GROUP BY T.ID,T.NUM_CAPACIDADE
        HAVING MIN(A.HORA_INICIO)>SYSDATE AND T.NUM_CAPACIDADE > (
          SELECT COUNT(*) FROM SIGA_CURSO_INSCRICAO I JOIN SIGA_CURSO_STATUS S ON S.ID=I.ID_STATUS
          WHERE I.ID_TURMA=T.ID AND S.DSC_STATUS='CONFIRMADO');
    END SP_LIST_ABERTAS_BY_COURSE;
    -- ------------------------------------------------------------
END PKG_SIGA_CURSO_TURMA;
/
