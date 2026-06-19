using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "cl_codcamp", "cl_codlsel")]
public partial class campli
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Campagna
    /// </summary>
    [Key]
    public short cl_codcamp { get; set; }

    /// <summary>
    /// Cod. id. lista selezionata
    /// </summary>
    [Key]
    public short cl_codlsel { get; set; }

    /// <summary>
    /// Data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cl_datains { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? cl_note { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cl_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cl_opnome { get; set; }
}
