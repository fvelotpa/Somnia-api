using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "TipoOp")]
[Table("ZRT_OP_SCHEDULATE")]
public partial class ZRT_OP_SCHEDULATE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string TipoOp { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    public DateOnly? DataOp { get; set; }

    public int? gg { get; set; }

    public DateOnly? DtUltOp { get; set; }

    [Unicode(false)]
    public string? NoteUltOp { get; set; }
}
