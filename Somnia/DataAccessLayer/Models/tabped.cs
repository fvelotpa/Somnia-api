using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codpeds")]
public partial class tabped
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice personalizzazione drop shipping
    /// </summary>
    [Key]
    public int tb_codpeds { get; set; }

    /// <summary>
    /// Percentuale acconto standard
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percacc { get; set; }

    /// <summary>
    /// Codice calendario
    /// </summary>
    public short tb_codcal { get; set; }

    /// <summary>
    /// Riporta note riga IC in OF
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripnoteriga { get; set; } = null!;

    /// <summary>
    /// Riporta note piede IC in OF
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripnotepiede { get; set; } = null!;

    /// <summary>
    /// Valore minimo per spedizioni da assicurare
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal tb_minvalass { get; set; }

    /// <summary>
    /// Percentuale da assicurare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_percass { get; set; }

    /// <summary>
    /// Crea OF già rilasciati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordrilasc { get; set; } = null!;

    /// <summary>
    /// Generazione immediata note di prelievo per magazz. non drop shipping
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gennp { get; set; } = null!;

    /// <summary>
    /// Aggiornamento automatico ordini da IC
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_aggorddaimp { get; set; } = null!;

    /// <summary>
    /// Storno automatico acconti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_stornaacc { get; set; } = null!;

    /// <summary>
    /// Articoli che identificano spese di trasporto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_codarttrasp { get; set; }

    /// <summary>
    /// Articoli che identificano spese di imballo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_codartimb { get; set; }

    /// <summary>
    /// Articoli che identificano spese vatie 
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_codartspese { get; set; }

    /// <summary>
    /// Forme di pagamento con anticipo al 100%
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_pagantic { get; set; }

    /// <summary>
    /// Articoli esclusi dal drop shipping
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_codartescl { get; set; }

    /// <summary>
    /// Serie predefinita per OF
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_serieof { get; set; } = null!;

    /// <summary>
    /// Tipo BF predefinito per OF
    /// </summary>
    public short tb_tipobfof { get; set; }

    /// <summary>
    /// Modello predefinito per OF
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modelloof { get; set; }

    /// <summary>
    /// Serie predefinita per NP
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_serienp { get; set; } = null!;

    /// <summary>
    /// Tipo BF predefinito per NP
    /// </summary>
    public short tb_tipobfnp { get; set; }

    /// <summary>
    /// Modello predefinito per NP
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? tb_modellonp { get; set; }

    /// <summary>
    /// Codice articolo per fatture di acconto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codartacc { get; set; }

    /// <summary>
    /// Genera fattura di acconto al 100%
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_genacctot { get; set; } = null!;

    /// <summary>
    /// Tipo BF per documenti emessi con valore 0
    /// </summary>
    public short tb_tipobfacctot { get; set; }
}
