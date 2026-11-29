COPY    START   0
FIRST   LDA     #5
        ADD     #3
        STA     RESULT
        LDA     VALUE
        RSUB
VALUE   WORD    10
RESULT  RESW    1
        END     FIRST
