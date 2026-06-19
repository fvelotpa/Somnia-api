using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe documenti di carico/scarico magazzino dettaglio taglie
/// </summary>
[PrimaryKey("instid", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga")]
[Table("MMTRANSTC")]
public partial class MMTRANSTC
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    ///                               | BLELBL : sempre zero
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo Documento   | BLELBL : C/F
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno                    | BLELBL : sempre zero
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento | BLELBL : sempre blank
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento  | BLELBL : conto (anagra)  (da moviva mi_contocf)
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// Riga documento   | BLELBL : sempre zero
    /// </summary>
    [Key]
    public int mm_riga { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A2 Importo complessivo cessione dei beni (IMPONIBILI)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant01 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A3 Importo compl. imposte relative cessioni di beni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant02 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A4 Importo complessivo rpestaz. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant03 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A5 Importo complessivo imposta relativa a prest. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant04 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A6Importo complessivo cessione dei beni (NON IMPONIBILI)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant05 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A7 Importo complessivo rpestaz. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant06 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A8 Importo complessivo Operazioni Esenti (OP.ESENTI)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant07 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A9 Importo complessivo Cessioni di beni (OP.NON SOGG. AD IVA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant08 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A10 Importo complessivo rpestaz. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant09 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A11 Importo complessivo note variazione relative a cess. di beni(NOTE VARIAZ: RELATIVE AD OP. COMUNICATE NELL&apos;ANNO)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant10 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A12 Importo complessivo imposta relativa a note di variaz per cess. di beni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant11 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A13 Importo complessivo note variazione relative a prestaz. di serv
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant12 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A14 Importo complessivo impostarelativa alle note variazione relative a prestaz. servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant13 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A15 Importo complessivo note di variaz. cessioni di beni (NOTE VARIAZ. RELATIVE AD ANNUALITA&apos; precedenti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant14 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A16 Importo complessivo delle imposte relative a  note di variaz. cessioni di beni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant15 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A17 Importo complessivo note di variaz.prestaz. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant16 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo) | BLELBL : A18 Importo complessivo imposta relativa a note di variaz.prestazioni di serv.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant17 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant18 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant19 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant20 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant21 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant22 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant23 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant24 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A19 Importo complessivo acqusiti dei beni (ACQUISTI IMPONIBILI)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis01 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A20 Importo compl. imposte relative acqusti  di beni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis02 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A21 Importo complessivoacquisti  di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis03 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A22 Importo complessivo imposta relativa a acquisti di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis04 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A23 Importo complessivo acquisti dei beni (ACQ. NON IMPONIBILI)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis05 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A24 Importo complessiv oacqusiti. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis06 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A25 Importo complessivo acquistii Esenti (ACQ.ESENTI)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis07 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A26 Importo complessivoacqusiti di beni (ACQ.NON SOGG. AD IVA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis08 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A27 Importo complessivo acq.  di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis09 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A28 Importo complessivo note variazione relative a acq di beni(NOTE VARIAZ: RELATIVE AD ACQ. COMUNICATE NELL&apos;ANNO)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis10 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A29 Importo complessivo imposta relativa a note di variaz per acq di beni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis11 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A30 Importo complessivo note variazione relative aacquisti. di serv
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis12 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A31 Importo complessivo imposta relativa alle note variazione relative acquisti. servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis13 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A32 Importo complessivo note di variaz. acq. di beni (NOTE VARIAZ. RELATIVE AD ANNUALITA&apos; precedenti)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis14 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A33 Importo complessivo delle imposte relative a  note di variaz. acq.i di beni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis15 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A34 Importo complessivo note di variazacq. di servizi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis16 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno | BLELBL : A35 Importo complessivo imposta relativa a note di variaz.acq. di serv.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis17 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis18 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis19 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis20 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis21 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis22 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis23 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis24 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis01 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis02 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis03 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis04 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis05 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A7
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis06 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A8
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis07 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A9
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis08 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A10
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis09 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A11
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis10 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A12
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis11 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A13
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis12 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A14
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis13 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A15
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis14 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A16
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis15 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A17
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis16 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np  | BLELBL : flag per campo A18
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis17 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis18 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis19 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis20 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis21 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis22 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis23 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis24 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A19
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae01 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A20
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae02 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A21
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae03 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A22
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae04 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A23
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae05 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A24
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae06 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A25
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae07 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A26
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae08 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A27
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae09 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A28
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae10 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A29
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae11 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A30
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae12 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A31
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae13 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A32
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae14 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A33
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae15 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A34
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae16 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : flag per campo A35
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae17 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae18 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae19 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae20 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae21 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae22 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae23 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)  | BLELBL : numero progressivo per ordinamento record (ordine alfabetico)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae24 { get; set; }
}
