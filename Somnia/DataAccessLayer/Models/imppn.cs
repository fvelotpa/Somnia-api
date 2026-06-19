using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Importazione mov. contabili
/// </summary>
[PrimaryKey("pn_progr", "codditt")]
[Table("imppn")]
public partial class imppn
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo automatico (counter)
    /// </summary>
    [Key]
    public int pn_progr { get; set; }

    /// <summary>
    /// Data registrazione (K)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datreg { get; set; }

    /// <summary>
    /// Numero registrazione (K)(solo indicativo: serve per raggruppare le righe, le reg. vengono rinumerate comuqnue)
    /// </summary>
    public int pn_numreg { get; set; }

    /// <summary>
    /// Riga registrazione (K)
    /// </summary>
    public int pn_riga { get; set; }

    /// <summary>
    /// Cod. conto
    /// </summary>
    public int pn_conto { get; set; }

    /// <summary>
    /// Codice Causale
    /// </summary>
    public short pn_causale { get; set; }

    /// <summary>
    /// Gest. partite (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_partite { get; set; } = null!;

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_darave { get; set; } = null!;

    /// <summary>
    /// Importo (in negativo i mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_importo { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pn_datdoc { get; set; }

    /// <summary>
    /// Sere documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfdoc { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int pn_numdoc { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short pn_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero Partita
    /// </summary>
    public int pn_numpar { get; set; }

    /// <summary>
    /// Descrizione supllementare (anche in pa_note)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? pn_descr { get; set; }

    /// <summary>
    /// Esercizio competenza (PRINOT/PRIANA)
    /// </summary>
    public short pn_escomp { get; set; }

    /// <summary>
    /// Codice conto di contropartita (PRINOT/SCADEN/PRIANA) (anagra) (è il conto CF se moviva)
    /// </summary>
    public int pn_controp { get; set; }

    /// <summary>
    /// Numero Protocollo
    /// </summary>
    public int pn_numpro { get; set; }

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpro { get; set; } = null!;

    /// <summary>
    /// Codice valuta
    /// </summary>
    public short pn_codvalu { get; set; }

    /// <summary>
    /// Importo imponibile in valuta (negativo se mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_impval { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_cambio { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_integr { get; set; } = null!;

    /// <summary>
    /// Data valuta finanziaria
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtvaluta { get; set; }

    /// <summary>
    /// Dalla Data competenza econom. (PRINOT/PRIANA)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datini { get; set; }

    /// <summary>
    /// Alla Data competenza econom. (PRINOT/PRIANA)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_datfin { get; set; }

    /// <summary>
    /// Descr. per L.G. e partitari
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pn_descauc { get; set; }

    /// <summary>
    /// data scadenza (SCADEN) (K scad)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pn_datsca { get; set; }

    /// <summary>
    /// Insoluto (S/N) (SCADEN)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_insolu { get; set; } = null!;

    /// <summary>
    /// Cod. Pagamento (SCADEN)
    /// </summary>
    public short pn_codpaga { get; set; }

    /// <summary>
    /// Tipo pagamento (SCADEN)
    /// </summary>
    public short pn_tippaga { get; set; }

    /// <summary>
    /// Codice Ns. Banca per incasso/pagamento (SCADEN)
    /// </summary>
    public short pn_codbanc { get; set; }

    /// <summary>
    /// Numero rata (SCADEN) (solo indicativo se nuova scadenza :  se chiude la scadenza la corrisp. avviene per data scadenza)
    /// </summary>
    public short pn_numrata { get; set; }

    /// <summary>
    /// Cod. conto di CA  (PRIANA)
    /// </summary>
    public int pn_contoca { get; set; }

    /// <summary>
    /// cod. centro CA (PRIANA)
    /// </summary>
    public short pn_codcena { get; set; }

    /// <summary>
    /// Cod. Linea (PRIANA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pn_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. commessa (PRIANA)
    /// </summary>
    public int pn_commeca { get; set; }

    /// <summary>
    /// Sottocommessa (PRIANA)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string pn_subcommeca { get; set; } = null!;

    /// <summary>
    /// Elaborato in import (S/N) &apos; ......fin qui 11
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_elab { get; set; } = null!;

    /// <summary>
    /// Tipo rk  in import (C=mov. contabile (PRINOT) S=scadenza Z=mov. di CA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tiporkinp { get; set; } = null!;

    /// <summary>
    /// numero di riga all&apos;interno del castelletto IVA (se 0, non è una riga iva, se &lt;&gt;0 -&gt; anche in MOVIVA)
    /// </summary>
    public int pn_rigaiva { get; set; }

    /// <summary>
    /// Tipo trattamento scadenza:  N=nuova S=salda/conto su scad. preesistente (SCADEN)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tiposcad { get; set; } = null!;

    /// <summary>
    /// quantità (PRIANA) (negativo se avere)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_paquant { get; set; }

    /// <summary>
    /// un. misura (PRIANA)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pn_paunmis { get; set; } = null!;

    /// <summary>
    /// Tipoorigine (PRIANA) C=contab. generale, O=ore manodopera, A=pura analitica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_paorigine { get; set; } = null!;

    /// <summary>
    /// cod. operaio CA (PRIANA)
    /// </summary>
    public short pn_codcope { get; set; }

    /// <summary>
    /// cod. lavorazione CA (PRIANA)
    /// </summary>
    public short pn_codlavo { get; set; }

    /// <summary>
    /// tipo ore manodopera (PRIANA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tipore { get; set; } = null!;

    /// <summary>
    /// Data competenza iva (MOVIVA)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtcomiva { get; set; }

    /// <summary>
    /// Data competenza plafond (MOVIVA)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pn_dtcomplaf { get; set; }

    /// <summary>
    /// Acquisto destinato alla rivendita S/N (per la ventilazione)(MOVIVA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_rivend { get; set; } = null!;

    /// <summary>
    /// Tipo registro iva (MOVIVA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pn_tregiva { get; set; } = null!;

    /// <summary>
    /// Numero registro Iva (MOVIVA)
    /// </summary>
    public short pn_nregiva { get; set; }

    /// <summary>
    /// Codice Iva (MOVIVA)
    /// </summary>
    public short pn_codiva { get; set; }

    /// <summary>
    /// Aliquota Iva (MOVIVA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_aliqiva { get; set; }

    /// <summary>
    /// Perc. indetraibilita&apos; (MOVIVA)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pn_indetr { get; set; }

    /// <summary>
    /// Imponibile (negativo se mov. avere) (MOVIVA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_imponib { get; set; }

    /// <summary>
    /// Imponibile in valuta (MOVIVA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pn_imponibval { get; set; }

    /// <summary>
    /// Tipo acquisto / tipo cessione (MOVIVA)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? pn_tipacq { get; set; }
}
