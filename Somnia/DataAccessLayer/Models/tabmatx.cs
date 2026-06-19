using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codmatx")]
[Table("tabmatx")]
public partial class tabmatx
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. modalità di creazione matricola
    /// </summary>
    [Key]
    public short tb_codmatx { get; set; }

    /// <summary>
    /// Descrizione  modalità di creazione matricola
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desmatx { get; set; }

    /// <summary>
    /// Tipo creazione prima parte cod. matricola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod1 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione seconda parte cod. matricola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod2 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione terza parte cod. matricola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod3 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione quarta parte cod. matricola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod4 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione quinta parte cod. matricola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod5 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione sesta parte cod. matricola
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod6 { get; set; } = null!;

    /// <summary>
    /// Testo fisso (utilizzato con tb_tipocod = &apos;X&apos;)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_testofisso { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod1 nel codice matricola
    /// </summary>
    public short tb_lencod1 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod2 nel codice matricola
    /// </summary>
    public short tb_lencod2 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod3 nel codice matricola
    /// </summary>
    public short tb_lencod3 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod4 nel codice matricola
    /// </summary>
    public short tb_lencod4 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod5 nel codice matricola
    /// </summary>
    public short tb_lencod5 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod6 nel codice matricola
    /// </summary>
    public short tb_lencod6 { get; set; }
}
