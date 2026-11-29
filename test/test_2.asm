COPY    START   1000
FIRST   LDA     =C'EOF'
        STA     RESULT
        LDX     #0
LOOP    LDCH    BUFFER,X
        J       LOOP
        LTORG
        LDA     =X'05'
        JSUB    LATER
        RSUB
VALUE   WORD    10
BUFFER  BYTE    C'HELLO'
FLAG    BYTE    X'F1'
RESULT  RESW    1
BUFF2   RESB    10
LATER   RSUB
        END     FIRST