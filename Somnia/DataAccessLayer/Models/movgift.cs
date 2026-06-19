using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti di vendita ed utilizzo gift card , buoni ...
/// </summary>
[PrimaryKey("codditt", "mg_nummov")]
[Table("movgift")]
public partial class movgift
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero movimento
    /// </summary>
    [Key]
    public int mg_nummov { get; set; }

    /// <summary>
    /// Codice barcode
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mg_barcode { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mg_codart { get; set; } = null!;

    /// <summary>
    /// Valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mg_valore { get; set; }

    /// <summary>
    /// Data inizio validità gift card / buono ...
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mg_dtinizio { get; set; }

    /// <summary>
    /// Data scadenza gift card / buono ....
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mg_dtscad { get; set; }

    /// <summary>
    /// Data movimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mg_dtmov { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mg_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mg_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mg_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mg_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int mg_riga { get; set; }

    /// <summary>
    /// Tipo movimento (G=Gift Card, B= Buono, S=Buono Sconto...)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mg_fltipo { get; set; } = null!;

    /// <summary>
    /// Valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mg_valoreivato { get; set; }

    /// <summary>
    /// Cod. operatore di Operat
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mg_opnome { get; set; }

    /// <summary>
    /// Descrizione movimento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mg_descr { get; set; }

    /// <summary>
    /// Codice Tessera Interno
    /// </summary>
    public int mg_codtes { get; set; }

    /// <summary>
    /// Progressivo dei movimenti di cassa
    /// </summary>
    public int mg_progrcassa { get; set; }

    /// <summary>
    /// Importo minimo per l&apos;utilizzo del buono sconto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mg_valminuso { get; set; }

    /// <summary>
    /// Gift Card\Buono utilizzato come forma di pagamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mg_pagamento { get; set; } = null!;

    /// <summary>
    /// Tipo Documento Generazione Buono della Pratica di Reso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mg_tiporkgbp { get; set; } = null!;

    /// <summary>
    /// Anno Generazione Buono della Pratica di Reso
    /// </summary>
    public short mg_annogbp { get; set; }

    /// <summary>
    /// Serie documento Generazione Buono della Pratica di Reso
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mg_seriegbp { get; set; } = null!;

    /// <summary>
    /// Numero documento Generazione Buono della Pratica di Reso
    /// </summary>
    public int mg_numdocgbp { get; set; }
}
