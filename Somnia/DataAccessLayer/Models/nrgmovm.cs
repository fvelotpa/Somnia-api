using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe documenti (energy)
/// </summary>
[Table("nrgmovm")]
[Index("mm_codart", Name = "nrgmovm_key10")]
[Index("mm_progr", Name = "nrgmovm_tm_progr", IsUnique = true)]
public partial class nrgmovm
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (contatore)
    /// </summary>
    [Key]
    public int mm_progr { get; set; }

    /// <summary>
    /// progressivo identificativo del record della testata
    /// </summary>
    public int mm_tmprogr { get; set; }

    /// <summary>
    /// Tipo Documento (vedi nrgtestm)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int mm_riga { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short mm_magaz { get; set; }

    /// <summary>
    /// Cod. Causale Magaz.
    /// </summary>
    public short mm_causale { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mm_codart { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mm_descr { get; set; }

    /// <summary>
    /// Descrizione articolo (estensione)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? mm_desint { get; set; }

    /// <summary>
    /// Unita&apos; di misura/Confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_unmis { get; set; } = null!;

    /// <summary>
    /// Colli (rif. a unit.mis./confezione)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_colli { get; set; }

    /// <summary>
    /// Un. misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mm_ump { get; set; } = null!;

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    /// <summary>
    /// Prezzo (di fatturazione) in lire iva esclusa
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_prezzo { get; set; }

    /// <summary>
    /// 1.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont1 { get; set; }

    /// <summary>
    /// 2.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont2 { get; set; }

    /// <summary>
    /// 3.o sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_scont3 { get; set; }

    /// <summary>
    /// Valore riga
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valore { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mm_codiva { get; set; }

    /// <summary>
    /// Cod. Contropartita  (per contab. generale e analitica)
    /// </summary>
    public short mm_controp { get; set; }

    /// <summary>
    /// Codice Linea (C.A.)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mm_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa di C.A.
    /// </summary>
    public int mm_commeca { get; set; }

    /// <summary>
    /// Subcommessa di C.A.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mm_subcommeca { get; set; } = null!;

    /// <summary>
    /// Codice Centro (C.A.)
    /// </summary>
    public int mm_codcena { get; set; }

    /// <summary>
    /// Codice Conto di Contropartita (C.A.) (.. da vedere se impostare)
    /// </summary>
    public int mm_contocontr { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datfin { get; set; }

    /// <summary>
    /// note (o anche estensione descrizione riga)
    /// </summary>
    [Unicode(false)]
    public string? mm_note { get; set; }

    /// <summary>
    /// Perc. provvigioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv { get; set; }

    /// <summary>
    /// Perc. provvigioni 2.o agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv2 { get; set; }

    /// <summary>
    /// valore provvigioni riga
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv { get; set; }

    /// <summary>
    /// valore  provvigioni riga 2.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv2 { get; set; }

    /// <summary>
    /// Codice Nomenclatura combinata (Intrastat)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mm_codnomc { get; set; }

    /// <summary>
    /// Massa in Kg. (Intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_massakg { get; set; }

    /// <summary>
    /// Massa in un.mis. alternativa (intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_massaum2 { get; set; }

    /// <summary>
    /// Valore statistico (intrastat)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_valstat { get; set; }

    /// <summary>
    /// Provincia di origine (intrastat)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mm_proorig { get; set; }

    /// <summary>
    /// Percentuale valore statistico (Intrastat)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_percvst { get; set; }

    /// <summary>
    /// desc. commessa (per scambio id commessa con energy)(numero della presa di corrente)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mm_descomm { get; set; }

    /// <summary>
    /// Importo provv. 3.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv3 { get; set; }

    /// <summary>
    /// Importo provv. 4.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv4 { get; set; }

    /// <summary>
    /// Importo provv. 5.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_vprovv5 { get; set; }

    /// <summary>
    /// Perc. 3.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv3 { get; set; }

    /// <summary>
    /// Perc. 4.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv4 { get; set; }

    /// <summary>
    /// Perc. 5.a provvigione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_provv5 { get; set; }
}
