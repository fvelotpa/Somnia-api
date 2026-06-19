using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scadenze per calcolo int. di mora
/// </summary>
[PrimaryKey("codditt", "sc_progr")]
[Table("scaintm")]
[Index("sc_conto", "sc_annpar", "sc_alfpar", "sc_numpar", "sc_numrata", "codditt", Name = "scaintm_keysec")]
public partial class scaintm
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo per ditta
    /// </summary>
    [Key]
    public int sc_progr { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int sc_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short sc_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    public int sc_numpar { get; set; }

    /// <summary>
    /// Numero rata
    /// </summary>
    public short sc_numrata { get; set; }

    /// <summary>
    /// Data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sc_datsca { get; set; }

    /// <summary>
    /// Causale
    /// </summary>
    public short sc_causale { get; set; }

    /// <summary>
    /// Descrizione supllementare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sc_descr { get; set; }

    /// <summary>
    /// Attiva(D)/Passiva(A)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_darave { get; set; } = null!;

    /// <summary>
    /// Importo (in negativo se in Avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importo { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_importoda { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datdoc { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int sc_numdoc { get; set; }

    /// <summary>
    /// Insoluto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_insolu { get; set; } = null!;

    /// <summary>
    /// Cod. Pagamento
    /// </summary>
    public short sc_codpaga { get; set; }

    /// <summary>
    /// Tipo pagamento
    /// </summary>
    public short sc_tippaga { get; set; }

    /// <summary>
    /// Codice Ns. Banca per incasso/pagamento
    /// </summary>
    public short sc_codbanc { get; set; }

    /// <summary>
    /// Numero solleciti inviati
    /// </summary>
    public short sc_sollec { get; set; }

    /// <summary>
    /// Codice valuta
    /// </summary>
    public short sc_codvalu { get; set; }

    /// <summary>
    /// Importo in valuta (in negativo se in Avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impval { get; set; }

    /// <summary>
    /// Importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impvalda { get; set; }

    /// <summary>
    /// Codice agente
    /// </summary>
    public short sc_codcage { get; set; }

    /// <summary>
    /// Cod. Contropartita (cod. cliente  per RB in portafoglio)
    /// </summary>
    public int sc_controp { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_cambio { get; set; }

    /// <summary>
    /// Imposto spese insoluto (da addebitare al cliente)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_speins { get; set; }

    /// <summary>
    /// Anno del n. effetto
    /// </summary>
    public short sc_anneff { get; set; }

    /// <summary>
    /// Num. effetto
    /// </summary>
    public int sc_numeff { get; set; }

    /// <summary>
    /// Data registraz. contabile dell&apos;emissione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_datreg { get; set; }

    /// <summary>
    /// Num. registraz. contabile dell&apos;emissione
    /// </summary>
    public int sc_numreg { get; set; }

    /// <summary>
    /// Reg. di pn integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;

    /// <summary>
    /// Numero di protocollo iva acquisto
    /// </summary>
    public int sc_numprot { get; set; }

    /// <summary>
    /// alfa (serie) protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpro { get; set; } = null!;

    /// <summary>
    /// commessa
    /// </summary>
    public int sc_commeca { get; set; }

    /// <summary>
    /// sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string sc_subcommeca { get; set; } = null!;

    /// <summary>
    /// % int. 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_perint1 { get; set; }

    /// <summary>
    /// fino al (1.o periodo)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_finoal1 { get; set; }

    /// <summary>
    /// % int. 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_perint2 { get; set; }

    /// <summary>
    /// fino al (2.o periodo)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_finoal2 { get; set; }

    /// <summary>
    /// % int. 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sc_perint3 { get; set; }

    /// <summary>
    /// fino al (3.o periodo)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sc_finoal3 { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? sc_note { get; set; }

    /// <summary>
    /// tipo scadenza/priorità
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string sc_tiposcad { get; set; } = null!;

    /// <summary>
    /// Importo interessi (in negativo se in note di accredito)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sc_impint { get; set; }
}
