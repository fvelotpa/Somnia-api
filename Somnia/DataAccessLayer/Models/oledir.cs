using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "od_tipo", "od_tipodoc")]
[Table("oledir")]
public partial class oledir
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo oggetto OLE
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string od_tipo { get; set; } = null!;

    /// <summary>
    /// Tipo documento/ordine/offerta
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string od_tipodoc { get; set; } = null!;

    /// <summary>
    /// Percorso sorgente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? od_dirsource { get; set; }

    /// <summary>
    /// Percorso/nome sottocartella
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? od_dirsubtp { get; set; }
}
