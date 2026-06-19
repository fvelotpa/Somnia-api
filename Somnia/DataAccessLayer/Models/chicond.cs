using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("cc_idchicond", "cc_codchip", "codditt")]
[Table("chicond")]
public partial class chicond
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo chiave di condizionamento (globale, univoco)
    /// </summary>
    [Key]
    public int cc_idchicond { get; set; }

    /// <summary>
    /// Cod. chiave di percorso (categoria) interessata
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string cc_codchip { get; set; } = null!;

    /// <summary>
    /// valore chiave di percorso (categoria) interessata
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string cc_valchip { get; set; } = null!;
}
