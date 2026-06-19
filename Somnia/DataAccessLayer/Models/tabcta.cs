using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Voci di commessa
/// </summary>
[PrimaryKey("tb_codctas", "codditt")]
public partial class tabcta
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod.voce di commessa
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string tb_codctas { get; set; } = null!;

    /// <summary>
    /// Descr. task/voce di commessa
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string tb_desctas { get; set; } = null!;

    /// <summary>
    /// Un. misura qta
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_ump { get; set; } = null!;

    /// <summary>
    /// Un. misura lavoro
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_umwork { get; set; } = null!;

    /// <summary>
    /// livello (blank=qualsiasi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_livello { get; set; } = null!;

    /// <summary>
    /// Cod. tipo task ( inner join TABTTAS)
    /// </summary>
    public short tb_codttasd { get; set; }

    /// <summary>
    /// Conto di CA
    /// </summary>
    public int tb_contoca { get; set; }

    /// <summary>
    /// Centro di CA
    /// </summary>
    public short tb_codcena { get; set; }

    /// <summary>
    /// dare/avere di CA e altri valori (vedi task)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_darave { get; set; } = null!;

    /// <summary>
    /// Cod. linea CA
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcfam { get; set; } = null!;

    /// <summary>
    /// Tipo attività : 1=app. est.=forn.,  2=lav interna 3 = lav. Terzista 4=prelievo 5=appr. interno 6=sped cant 7=sped terz. 8=prel per lav interna 9=timesheet A=da CG 0=altro B=appr.mrp prod/cant C=appr.MRP sped.terz.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipotask { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro 6=solo qta(NG) 7=solo lav(NG)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestcost { get; set; } = null!;

    /// <summary>
    /// Si considera materiale già consegnato sul cantiere? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sulcant { get; set; } = null!;

    /// <summary>
    /// genera richiesta di acquisto ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_genrda { get; set; } = null!;

    /// <summary>
    /// Stringa di raggruppamento
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_strragg { get; set; } = null!;

    /// <summary>
    /// Numero layout predefinito
    /// </summary>
    public short tb_nlayout { get; set; }

    /// <summary>
    /// ricalcola durata/data fine attività (S=data fine/N=no/L=duratab e data fine)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ricdur { get; set; } = null!;

    [InverseProperty("tabcta")]
    public virtual ICollection<codctfo> codctfos { get; set; } = new List<codctfo>();

    [InverseProperty("tabcta")]
    public virtual ICollection<task> tasks { get; set; } = new List<task>();
}
