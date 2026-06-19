using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "in_idgruppo", "in_idinput")]
[Table("inpnest")]
public partial class inpnest
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. Gruppo nesting
    /// </summary>
    [Key]
    public int in_idgruppo { get; set; }

    /// <summary>
    /// N° Riga proposta
    /// </summary>
    [Key]
    public int in_idinput { get; set; }

    /// <summary>
    /// Id. Movimento
    /// </summary>
    public int in_idmov { get; set; }

    /// <summary>
    /// Angolo taglio 1
    /// </summary>
    public int in_angtagsx { get; set; }

    /// <summary>
    /// Angolo taglio 2
    /// </summary>
    public int in_angtagdx { get; set; }

    /// <summary>
    /// Lung. Lato maggiore del residuo
    /// </summary>
    public int in_lunglatosupres { get; set; }

    /// <summary>
    /// Angolo tagli o1 del residuo
    /// </summary>
    public int in_angtagsxres { get; set; }

    /// <summary>
    /// Angolo taglio 2 del rersiduo
    /// </summary>
    public int in_angtagdxres { get; set; }

    /// <summary>
    /// Lato profilo del residuo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_latoprofres { get; set; } = null!;

    /// <summary>
    /// N° tagli
    /// </summary>
    public short in_numtagli { get; set; }

    /// <summary>
    /// Volume perso
    /// </summary>
    public int in_volumeperso { get; set; }

    /// <summary>
    /// file immagine
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? in_fileimg { get; set; }

    /// <summary>
    /// eseguito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_eseguito { get; set; } = null!;
}
