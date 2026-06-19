using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tessera
/// </summary>
[PrimaryKey("ret_codtes", "codditt")]
[Index("ret_barcode", Name = "refites_ret_barcode")]
public partial class refite
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Tessera Interno
    /// </summary>
    [Key]
    public int ret_codtes { get; set; }

    /// <summary>
    /// Descrizione Tipo Tessera
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ret_destes { get; set; }

    /// <summary>
    /// Codice Associato alla Tessera
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ret_barcode { get; set; } = null!;

    /// <summary>
    /// Intestatario tessera
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ret_intest { get; set; }

    /// <summary>
    /// Codice Tipo Tessera
    /// </summary>
    public int ret_codrett { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int ret_conto { get; set; }

    /// <summary>
    /// Data Scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ret_dtscad { get; set; }

    /// <summary>
    /// Codice Tessera Collegata per accumulo punti
    /// </summary>
    public int ret_tescoll { get; set; }

    /// <summary>
    /// Password per ritiro premio
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ret_pwd { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ret_ultagg { get; set; }

    /// <summary>
    /// Codice Destinazione per associazione a conto\destinazione
    /// </summary>
    public int ret_coddest { get; set; }

    /// <summary>
    /// Conto Capogruppo per Condizioni differite
    /// </summary>
    public int ret_contogruppo { get; set; }

    /// <summary>
    /// Destinazione Capogruppo per Condizioni differite
    /// </summary>
    public int ret_destgruppo { get; set; }

    /// <summary>
    /// Codice Agente (alternativo al Conto\Destinazione)
    /// </summary>
    public short ret_codcage { get; set; }

    /// <summary>
    /// Data Inizio validità contratto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ret_dtiniz { get; set; }

    /// <summary>
    /// Note Contratto
    /// </summary>
    [Unicode(false)]
    public string? ret_note { get; set; }

    /// <summary>
    /// Cod.canale
    /// </summary>
    public short ret_codcana { get; set; }
}
