using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Categorie fabbricati
/// </summary>
[PrimaryKey("tb_codcatf", "tb_anno")]
[Table("tabcatf")]
public partial class tabcatf
{
    /// <summary>
    /// Codice categoria
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codcatf { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descatf { get; set; }

    /// <summary>
    /// Tipo categoria
    /// </summary>
    public short tb_tipcat { get; set; }

    /// <summary>
    /// Tipo rendita (1=vani / 2=mq / 3=mc)
    /// </summary>
    public short tb_tipren { get; set; }

    /// <summary>
    /// Coefficiente moltiplicativo per nuove rendite
    /// </summary>
    public short tb_coeff { get; set; }
}
