using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contratti quadro testate
/// </summary>
[PrimaryKey("cqp_progr", "codditt")]
[Table("coqtest")]
public partial class coqtest
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. del contratto quadro
    /// </summary>
    [Key]
    public int cqp_progr { get; set; }

    /// <summary>
    /// Tipo commessa
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string cqp_codtcom { get; set; } = null!;

    /// <summary>
    /// Cod. Cliente
    /// </summary>
    public int cqp_conto { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cqp_descr { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? cqp_note { get; set; }

    /// <summary>
    /// Data aggiornamento (o inizio validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cqp_datagg { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cqp_datscad { get; set; }

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cqp_ultagg { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cqp_opnome { get; set; }

    /// <summary>
    /// numero listino
    /// </summary>
    public short? cqp_listino { get; set; }

    [InverseProperty("coqtest")]
    public virtual ICollection<coqmov> coqmovs { get; set; } = new List<coqmov>();
}
